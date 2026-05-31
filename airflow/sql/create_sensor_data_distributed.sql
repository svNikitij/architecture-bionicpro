CREATE TABLE IF NOT EXISTS sensor_data
AS sensor_data_local
ENGINE = Distributed('cluster1', default, sensor_data_local, toUInt32(cityHash64(country_code)))
