using Microsoft.Data.SqlClient;

public class UserRepository
{
    private readonly string _conn;

    public UserRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("SqlDb");
    }

    public void CreateUser(string username, string passwordHash, string email)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "INSERT INTO Users (Username, PasswordHash, Role , Email) VALUES (@u, @p, 'USER', @e)",
            con);

        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", passwordHash);
        cmd.Parameters.AddWithValue("@e", email);

        cmd.ExecuteNonQuery();
    }

    public string? GetPasswordHash(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "SELECT PasswordHash FROM Users WHERE Username=@u", con);
        cmd.Parameters.AddWithValue("@u", username);

        return cmd.ExecuteScalar()?.ToString();
    }

    public void AddFail(string user)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "UPDATE Users SET FailedAttempts = FailedAttempts + 1 WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", user);
        cmd.ExecuteNonQuery();
    }

    public int GetFailCount(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "SELECT FailedAttempts FROM Users WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", username);

        var result = cmd.ExecuteScalar();

        return result == null ? 0 : Convert.ToInt32(result);
    }


    public void LockUser(string user, string otp)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            @"UPDATE Users SET IsLocked=1, OtpCode=@o,
          OtpExpiry = DATEADD(minute,5,GETDATE())
          WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", user);
        cmd.Parameters.AddWithValue("@o", otp);
        cmd.ExecuteNonQuery();
    }
    public string GetEmail(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "SELECT Email FROM Users WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", username);

        return cmd.ExecuteScalar()?.ToString();
    }

    public bool VerifyOtp(string user, string otp)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
        @"SELECT COUNT(*) FROM Users
      WHERE Username=@u
      AND OtpCode=@o
      AND OtpExpiry > GETDATE()", con);

        cmd.Parameters.AddWithValue("@u", user);
        cmd.Parameters.AddWithValue("@o", otp);

        return (int)cmd.ExecuteScalar() > 0;
    }

    public void UnlockUser(string user)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
        @"UPDATE Users SET IsLocked=0,
      FailedAttempts=0,
      OtpCode=NULL WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", user);
        cmd.ExecuteNonQuery();
    }

    public bool IsUserLocked(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "SELECT IsLocked FROM Users WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", username);

        var result = cmd.ExecuteScalar();
        return result != null && Convert.ToBoolean(result);
    }

    public void ResetFailCount(string username)
    {
        using var con = new SqlConnection(_conn);
        con.Open();

        var cmd = new SqlCommand(
            "UPDATE Users SET FailedAttempts=0 WHERE Username=@u", con);

        cmd.Parameters.AddWithValue("@u", username);
        cmd.ExecuteNonQuery();
    }






}
