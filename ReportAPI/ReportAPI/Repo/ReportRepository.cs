using Octonica.ClickHouseClient;
using Dapper;

public class ReportRepository
{
    private readonly string _connectionString;

    public ReportRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private ClickHouseConnection GetConnection() => new (_connectionString);

    public async Task<IEnumerable<ReportData>> GetReportDataAsync(long userSub, int userSubType)
    {
        await using var conn = GetConnection();
        await conn.OpenAsync();

        var sql = $@"
            SELECT first_name, last_name, product_name, sensor_id, ts, value
            FROM user_data ud inner join sensor_data_local s on ud.sub = s.user_sub and ud.sub_type = s.user_sub_type 
            WHERE sub = {userSub} AND sub_type = {userSubType}
            ORDER BY sub
            LIMIT 100
        ";

        return await conn.QueryAsync<ReportData>(sql);
    }
}
