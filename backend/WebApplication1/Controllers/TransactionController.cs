using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using WebApplication1.Data;
using WebApplication1.DTO;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : Controller
    {
        private readonly AppDbContext _context;
        public TransactionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("balance")]
        public ApiResponse GetBalance(string PhoneNumber)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.PhoneNumber
                == PhoneNumber);
                if (user == null)
                {
                    response.Result = null;
                    response.Response = "User Not Found";
                    response.ResponseCode = "401";
                    return response;
                }
                else
                {
                    response.Result = user;
                    response.Response = "Balance Fetched Successfully";
                    response.ResponseCode = "200";
                    return response;
                }

            }

            catch (Exception ex)
            {
                response.Result = ex;
                response.Response = "Bad request !";
                response.ResponseCode = "400";
            }
            return response;
        }

        [HttpDelete("DeleteTransactionById")]
        public TransactionHistoryResponse DeleteTransactionById(int tid)
        {
            TransactionHistoryResponse response = new TransactionHistoryResponse();
            try
            {
                var transactions = _context.Transaction.Where(t => t.TransactionId == tid);
                _context.Transaction.RemoveRange(transactions);
                _context.SaveChanges();

                response.Result = null;
                response.Response = "Transaction Record Deleted";
                response.ResponseCode = "200";
                return response;
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.Response = ex.ToString();
                response.ResponseCode = "400";
            }
            return response;
        }

        [HttpDelete("history")]
        public TransactionHistoryResponse DeleteHistory(string phoneNumber)
        {
            TransactionHistoryResponse response= new TransactionHistoryResponse();
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.PhoneNumber
                == phoneNumber);
                if (user == null)
                {
                    response.Result = null;
                    response.Response = "User Not Found";
                    response.ResponseCode = "200";
                    return response;
                }
                else
                {
                    var transactions = _context.Transaction.Where(t => t.UserId == user.UserId);
                    _context.Transaction.RemoveRange(transactions);
                    _context.SaveChanges();

                    response.Result = null;
                    response.Response = "Transaction History Deleted";
                    response.ResponseCode = "200";
                    return response;
                }
            }
            catch(Exception ex)
            {
                response.Result = null;
                response.Response = ex.ToString();
                response.ResponseCode = "400";
            }
            return response;
        }
    }
}
