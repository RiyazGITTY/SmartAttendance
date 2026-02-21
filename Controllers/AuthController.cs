using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartAttendance.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartAttendance.Api.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly PasswordService _passwordService;
        private readonly UserRepository _repo;
        private readonly IConfiguration _config;
        private readonly EmailService _emailService;


        public AuthController(PasswordService passwordService,UserRepository repo,IConfiguration config,EmailService emailService)
        {
            _passwordService = passwordService;
            _repo = repo;
            _config = config;
            _emailService = emailService;
        }


        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hash = _passwordService.Hash(dto.Password);
            _repo.CreateUser(dto.Username, hash,dto.Email);

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // 1. Get hash from DB
            var dbHash = _repo.GetPasswordHash(dto.Username);
            if (dbHash == null)
                return Unauthorized("User not found");

            // 2. Hash input password
            var inputHash = _passwordService.Hash(dto.Password);

            // 3. Checking Account locked or not?
            if (_repo.IsUserLocked(dto.Username))
                return Unauthorized("Account locked. Please verify OTP.");


            if (dbHash != inputHash)
            {
                _repo.AddFail(dto.Username);

                var fails = _repo.GetFailCount(dto.Username);
                if (fails >= 5)
                {
                    var otp = new Random().Next(100000, 999999).ToString();
                    _repo.LockUser(dto.Username, otp);

                    var email = _repo.GetEmail(dto.Username);
                    await _emailService.SendOtp(email, otp);

                    // send email (next step)
                    return Unauthorized("Account locked. OTP sent to email.");
                }

                return Unauthorized("Invalid password");
            }

            _repo.ResetFailCount(dto.Username);



            // 3. Generate JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.Name, dto.Username)
        }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new
            {
                token = tokenHandler.WriteToken(token)
            });
        }


        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("You are authenticated!");
        }

        [HttpPost("verify-otp")]
        public IActionResult VerifyOtp(string username, string otp)
        {
            if (_repo.VerifyOtp(username, otp))
            {
                _repo.UnlockUser(username);
                return Ok("Account unlocked");
            }

            return BadRequest("Invalid or expired OTP");
        }

        [HttpGet("test-mail")]
        public async Task<string> TestMail()
        {
            try
            {
                await _emailService.SendOtp("mohamedryz777@gmail.com", "123456");
                return "Mail sent";
            }
            catch (Exception ex)
            {
                Console.WriteLine("EMAIL ERROR FULL:");
                Console.WriteLine(ex.ToString());
                throw;
            }

        }


    }




}
