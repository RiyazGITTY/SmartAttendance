using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/attendance")]
/*[Authorize] // 🔐 JWT required*/
public class AttendanceController : ControllerBase
{
    private readonly AttendanceRepository _repo;

    public AttendanceController(AttendanceRepository repo)
    {
        _repo = repo;
    }

    // ✅ Check In
    [HttpPost("checkin")]
    public IActionResult CheckIn()
    {
        var username = User.Identity.Name;

        if (string.IsNullOrEmpty(username))
            return Unauthorized("User not authenticated");

        if (_repo.AlreadyCheckedIn(username))
            return BadRequest("Already checked in today");

        _repo.CheckIn(username);

        return Ok("Checked in successfully");
    }

    // ✅ Check Out
    [HttpPost("checkout")]
    public IActionResult CheckOut()
    {
        var username = User.Identity.Name;

        _repo.CheckOut(username);

        return Ok("Checked out successfully");
    }

    // ✅ View today's attendance
    [HttpGet("my")]
    public IActionResult MyAttendance()
    {
        var username = User.Identity.Name;

        var data = _repo.GetToday(username);

        if (data == null)
            return NotFound("No attendance today");

        return Ok(data);
    }
}
