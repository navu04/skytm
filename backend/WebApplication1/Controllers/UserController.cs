using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DTO;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("basic-list")]
        public BasicList GetBasicList()
        {
            BasicList response = new BasicList();
            List<UserCustom> userlist = new List<UserCustom>();
            UserCustom obj = new UserCustom();

            try
            {
                var user = _context.Users.ToList();
                if (user == null)
                {
                    response.Result = null;
                    response.Response = "User Not Found";
                    response.ResponseCode = "200";
                    return response;
                }
                else
                {
                    

                    foreach (var u in user)
                    {
                        obj = new UserCustom();

                        obj.UserId = u.UserId;
                        obj.UserName = u.UserName;
                        obj.PhoneNumber = u.PhoneNumber;
                        

                        userlist.Add(obj);
                    }
                    response.Result = userlist;
                    response.Response = "Users Fetched Successfully";
                    response.ResponseCode = "200";
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.Response = ex.ToString();
                response.ResponseCode = "400";
            }
            return response;
        }
    }
}
