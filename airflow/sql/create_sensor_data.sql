CREATE TABLE IF NOT EXISTS sensor_data_local
(
    user_id UInt64,
    country_code FixedString(2),
    sensor_id UInt64,
    ts DateTime,
    value Float64,
    user_sub UInt64,
    user_sub_type UInt8
)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (user_id, ts);

