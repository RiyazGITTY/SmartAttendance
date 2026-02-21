using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;

namespace SmartAttendance.Api.Middleware
{
    public class ApiLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _conn;


        public ApiLogMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _conn = config.GetConnectionString("SqlDb");
        }

        public async Task Invoke(HttpContext ctx)
        {
            try { 
            await _next(ctx);

            var username = ctx.User?.Identity?.Name ?? "anonymous";

            using var con = new SqlConnection(_conn);
            await con.OpenAsync();

            var cmd = new SqlCommand("Insert into Apilogs (Username, Path, Method, StatusCode) values (@u,@p,@m,@s)", con);

            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", ctx.Request.Path.ToString());
            cmd.Parameters.AddWithValue("@m", ctx.Request.Method);
            cmd.Parameters.AddWithValue("@s", ctx.Response.StatusCode);

            await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                 Console.WriteLine("LOG ERROR: " + ex.Message);
                 throw;
            }

        }
    }
}
