using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using WebApplication1.Data;
using WebApplication1.DTO;
using WebApplication1.Modals;

namespace WebApplication1.Controllers
{
    //Defining Swagger path
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("Register")]

        public ApiResponse Register(RegisterDto dto)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if(_context.Users.Any(u=> u.PhoneNumber == dto.PhoneNumber))
                {
                    response.Result = null;
                    response.Response = "This phone number is already registered";
                    response.ResponseCode = "200";
                    return response;

                }
                var user = new User
                {
                    UserName = dto.Username,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    Gender = dto.Gender,
                    Password = dto.Password,
                    ImageUrl = "null",
                    Amount = 0,
                    IsAdmin = dto.IsAdmin
                };
                try
                {
                    _context.Users.Add(user);
                    _context.SaveChanges();

                    response.Result = user;
                    response.Response = "Registered Successfully !!";
                    response.ResponseCode = "200";
                    return response;
                }
                
                catch (Exception ex)
                {
                    response.Result = null;
                    response.Response = ex.ToString();
                    response.ResponseCode = "400";
                    return response;
                }
               
                }
            catch(Exception ex) 
            {
                response.Result = null;
                response.Response = ex.ToString();
                response.ResponseCode = "400";
                Console.WriteLine(ex.Message);
                return response;
                
            }
            
        }
        [HttpPost("login")]
        public ApiResponse Login(LoginDto dto)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.PhoneNumber
                    == dto.PhoneNumber && u.Password == dto.Password);
                if(user == null)
                {
                    response.Result = null;
                    response.Response = "Invalid Credentials";
                    response.ResponseCode = "200";
                }
                else
                {
                    response.Result = user;
                    response.Response = "Login Successfully !!";
                    response.ResponseCode = "200";
                }
            }
            catch(Exception ex) {
                response.Result = ex;
                response.Response = "Bad request !";
                response.ResponseCode = "400";
            }
            return response;
        }
    }
}
