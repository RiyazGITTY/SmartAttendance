using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    private readonly IConfiguration _config;

    public TestController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public string Test()
    {
        using var con = new SqlConnection(
            _config.GetConnectionString("SqlDb"));
        con.Open();
        return "MS SQL Connected Successfully";
    }
}
