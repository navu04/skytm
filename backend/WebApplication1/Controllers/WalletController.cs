using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using WebApplication1.Data;
using WebApplication1.DTO;
using WebApplication1.Modals;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : Controller
    {
        private readonly AppDbContext _context;
        public WalletController(AppDbContext context) 
        {
            _context = context;
            
        }
        [HttpPost("add")]

        public AmtTransactionResponse AddMoney(AddMoneyDto dto)
        {
            AmtTransactionResponse response = new AmtTransactionResponse();
            var user = _context.Users.FirstOrDefault(u=> u.PhoneNumber
            ==dto.PhoneNumber);
            if (user == null)
            {
                response.Response = "User Not Found";
                response.ResponseCode = "200";
                return response;
            }
            else
            {
                user.Amount += dto.Amount;

                _context.Transaction.Add(new Transaction
                {
                    UserId = user.UserId,
                    ReceiverId = user.UserId,
                    TransactionType = "Wallet",
                    InitialAmount = user.Amount - dto.Amount,
                    TransferAmount = dto.Amount
                });

                _context.SaveChanges();
                response.Amount = user.Amount;
                response.Response = "Amount Added Successfully!";
                response.ResponseCode = "200";
                return response;
            }
        }

        [HttpPost("transfer")]
        public AmtTransactionResponse TransferMoney(TransferMoneyDto dto)
        {
            AmtTransactionResponse response = new AmtTransactionResponse();
            
            var user = _context.Users.FirstOrDefault(u =>
            u.PhoneNumber == dto.SenderPhoneNumber);
            var user1 = _context.Users.FirstOrDefault(u =>
            u.PhoneNumber == dto.ReceiverPhoneNumber);
            
            if (user == null || user1 == null)
            {
                response.Response = "User Not Found";
                response.ResponseCode = "401";
                return response;
            }
            if(user.Amount <= dto.Amount)
            {
                response.Result = null;
                response.Response = "Insufficient Balance";
                response.ResponseCode = "200";
                return response;
            }
            else
            {
                user.Amount -= dto.Amount;

                _context.Transaction.Add(new Transaction
                {
                    UserId = user.UserId,
                    ReceiverId = user1.UserId,
                    TransactionType = "Debit",
                    InitialAmount = user.Amount + dto.Amount,
                    TransferAmount = dto.Amount
                });

                user1.Amount += dto.Amount;

                _context.Transaction.Add(new Transaction
                {
                    UserId = user1.UserId,
                    ReceiverId = user.UserId,
                    TransactionType = "Credit",
                    InitialAmount = user1.Amount - dto.Amount,
                    TransferAmount = dto.Amount
                });

                _context.SaveChanges();
                response.Amount = user.Amount;
                response.Response = "Amount Added Successfully!";
                response.ResponseCode = "200";
                return response;
            }
        }

        [HttpGet("History")]
        public TransactionHistoryResponse GetTransactionHistory(string phoneNumber)
        {
            TransactionHistoryResponse response = new TransactionHistoryResponse();
            List<TransactionCustom> relist =  new List<TransactionCustom>();
            TransactionCustom obj = new TransactionCustom();

            try
            {
                var user = _context.Users.FirstOrDefault(u =>
                u.PhoneNumber == phoneNumber);
                if (user == null)
                {
                    response.Result = null;
                    response.Response = "User Not Found";
                    response.ResponseCode = "200";
                    return response;
                }
                else
                {
                    var history = _context.Transaction.Where(t => t.UserId == user.UserId).OrderByDescending(t => t.TransactionDate).ToList();

                    foreach (var transaction in history) {
                        obj = new TransactionCustom();

                        var Receiveruserdata = _context.Users.Where(w => w.UserId == transaction.ReceiverId).FirstOrDefault();

                        obj.TransactionDate = transaction.TransactionDate;
                        obj.UserId = transaction.UserId;
                        obj.TransactionId = transaction.TransactionId;
                        obj.ReceiverPhoneNumber = Receiveruserdata.PhoneNumber;
                        obj.ReceiverName = Receiveruserdata.UserName;
                        obj.TransactionType = transaction.TransactionType;
                        obj.ReceiverId = transaction.ReceiverId;
                        obj.InitialAmount = transaction.InitialAmount;
                        obj.TransferAmount = transaction.TransferAmount;


                        relist.Add(obj);
                    }
                    response.Result = relist;
                    response.Response = "History Fetched Successfully";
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
