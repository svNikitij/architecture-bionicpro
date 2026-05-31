from airflow import DAG
from airflow.operators.python import PythonOperator
from datetime import datetime
import psycopg2
import clickhouse_connect
import time

POSTGRES_CONN = {
    "dbname": "crm_db",
    "user": "crm_user",
    "password": "crm_pass",
    "host": "postgres-crm",
    "port": 5432,
}

CLICKHOUSE_CONN = {
    "host": "clickhouse-server",
    "port": 8123,
    "username": "admin",
    "password": "admin123",
}

def extract_from_postgres():
    conn = psycopg2.connect(**POSTGRES_CONN)
    cur = conn.cursor()
    cur.execute("""
        SELECT u.first_name, u.last_name, u.sub::bigint, u.sub_type::int,
               p.product_guid, p.product_name
        FROM users u
        JOIN user_products up ON u.id = up.user_id
        JOIN products p ON up.product_id = p.id
    """)
    rows = cur.fetchall()
    cur.close()
    conn.close()
    return rows

def upsert_to_clickhouse(ti):
    rows = ti.xcom_pull(task_ids="extract")
    client = clickhouse_connect.get_client(**CLICKHOUSE_CONN)
    version = int(time.time())
    enriched = [tuple(r) + (version,) for r in rows]  # добавляем версию
    client.insert(
        "user_data",
        enriched,
        column_names=[
            "first_name", "last_name", "sub", "sub_type", "product_guid", "product_name", "version"
        ],
    )

with DAG(
    dag_id="crm_to_clickhouse_upsert",
    start_date=datetime(2025, 1, 1),
    schedule_interval="@hourly",
    catchup=False,
    tags=["etl", "clickhouse", "crm"]
) as dag:

    extract = PythonOperator(
        task_id="extract",
        python_callable=extract_from_postgres
    )

    load = PythonOperator(
        task_id="upsert",
        python_callable=upsert_to_clickhouse
    )

    extract >> load
