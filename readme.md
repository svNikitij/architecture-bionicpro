## Состав docker-compose

Один `docker-compose` запускает следующие сервисы:

- **Keycloak** и **KeycloakDB**: пользователи и необходимый маппинг.
- **ClickHouse**.
- **Postgres** с CRM: на старте заполняется тестовыми данными пользователей.
- **Airflow** с 3 DAG:
    - инициализация таблиц в ClickHouse для данных сенсоров (с тестовыми данными),
    - инициализация таблиц для данных пользователей,
    - upsert данных пользователей из CRM.
- **Бэкенд report-api**: отдаёт данные по сенсорам и пользователям из ClickHouse по `sub` и `issuer` в токене.
- **Фронтенд**: получает токен из Keycloak, обращается с ним к бэкенду и отображает отчёт.

Для запуска
```docker
docker compose build
docker compose up
```

http://localhost:3000/
Аутентификация в KeyCloak svNikitij password

Скриншоты работы
Авторизация с доступом к отчету
![img.png](screen/img.png)
![img.png](screen/img_1.png)
![img.png](screen/img_2.png)
Авторизация без доступа к отчету
![img.png](screen/img_3.png)
![img.png](screen/img_4.png)


