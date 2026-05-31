from airflow import DAG
from airflow.operators.python import PythonOperator
from datetime import datetime
import clickhouse_connect
from pathlib import Path

# функция для соединения
def get_client():
    return clickhouse_connect.get_client(host="clickhouse-server", port=8123, user="admin", password="admin123")

# вспомогательная функция для чтения SQL
def run_sql_from_file(filename):
    client = get_client()
    sql_path = Path(__file__).resolve().parents[1] / "sql" / filename
    with open(sql_path, "r", encoding="utf-8") as f:
        query = f.read()
    client.command(query)

# таск 1: создать таблицы
def create_tables():
    run_sql_from_file("create_sensor_data.sql")
    run_sql_from_file("insert_sensor_data.sql")


with DAG(
    dag_id="clickhouse_sensor_init",
    start_date=datetime(2025, 1, 1),
    schedule_interval="@once",  # выполнится один раз
    catchup=False,
    tags=["clickhouse", "init", "telemetry"]
) as dag:

    t1 = PythonOperator(
        task_id="create_tables",
        python_callable=create_tables
    )

    t1