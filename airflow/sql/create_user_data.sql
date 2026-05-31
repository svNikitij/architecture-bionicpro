CREATE TABLE IF NOT EXISTS user_data
(
    first_name String,
    last_name String,
    sub UInt64,
    sub_type UInt32,
    product_guid UUID,
    product_name String,
    version UInt64
)
ENGINE = ReplacingMergeTree(version)
ORDER BY (sub, product_guid);
