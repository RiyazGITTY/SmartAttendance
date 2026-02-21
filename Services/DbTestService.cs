using Microsoft.Data.SqlClient;

public class DbTestService
{
    private readonly string _conn;

    public DbTestService(IConfiguration config)
    {
        _conn = config.GetConnectionString("OracleDb");
    }

    public string Test()
    {
        using var con = new SqlConnection(_conn);
        con.Open();
        return "Oracle Connected Successfully";
    }
}
