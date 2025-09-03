using WebApplication1.Modals;

namespace WebApplication1.DTO
{
    public class ApiResponse
    {   
        public User Result { get; set; }
        public string Response {  get; set; }
        public string ResponseCode { get; set; }
    }

    public class RegisterDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }
    }
    public class LoginDto
    {
        public string PhoneNumber { get; set; }

        public string Password { get; set; }
    }
    
    public class AmtTransactionResponse
    {
        public decimal Amount { get; set; }
        public string Response { get; set; }
        public string ResponseCode { get; set; }
        public User Result { get; set; }
    }
    public class AddMoneyDto
    {
        public string PhoneNumber { get; set; }
        public decimal Amount { get; set; }
    }

    public class TransferMoneyDto
    {
        public string SenderPhoneNumber { get; set; }
        public string ReceiverPhoneNumber { get; set; }
        public decimal Amount { get; set; }
    }

    public class TransactionHistoryResponse
    {
        public List<TransactionCustom> Result { get; set; }

        public string Response { get; set; }

        public string ResponseCode { get; set; }

    }

    public class TransactionCustom
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public int ReceiverId { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverPhoneNumber { get; set; }
        public string TransactionType { get; set; } //Debit / Credit/ Wallet
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public decimal InitialAmount { get; set; }
        public decimal TransferAmount { get; set; }
    }

    public class BasicList
    {
        public List<UserCustom> Result { get; set; }

        public string Response { get; set; }
        public string ResponseCode { get; set; }
    }

    public class UserCustom
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }

    }
}
