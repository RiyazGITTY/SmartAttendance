using Microsoft.Data.SqlClient;

public class AttendanceRepository
{
    private readonly string _conn;

    public AttendanceRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("SqlDb");
    }

    public bool AlreadyCheckedIn(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Attendance WHERE Username=@u AND Date=CAST(GETDATE() AS DATE)", con);

        cmd.Parameters.AddWithValue("@u", username);

        return (int)cmd.ExecuteScalar() > 0;
    }

    public void CheckIn(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            @"INSERT INTO Attendance (Username, CheckInTime, Date)
              VALUES (@u, GETDATE(), CAST(GETDATE() AS DATE))", con);

        cmd.Parameters.AddWithValue("@u", username);
        cmd.ExecuteNonQuery();
    }

    public void CheckOut(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            @"UPDATE Attendance
              SET CheckOutTime = GETDATE()
              WHERE Username=@u
              AND Date=CAST(GETDATE() AS DATE)", con);

        cmd.Parameters.AddWithValue("@u", username);
        cmd.ExecuteNonQuery();
    }

    public object GetToday(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            @"SELECT * FROM Attendance
              WHERE Username=@u
              AND Date=CAST(GETDATE() AS DATE)", con);

        cmd.Parameters.AddWithValue("@u", username);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read()) return null;

        return new
        {
            Username = reader["Username"].ToString(),
            CheckIn = reader["CheckInTime"],
            CheckOut = reader["CheckOutTime"]
        };
    }
}
