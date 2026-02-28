namespace MarketPro.Application.Services.Users.Commands.RegisterUser
{
    public class ResultRegisterUserDto
    {
        public long UserId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}
