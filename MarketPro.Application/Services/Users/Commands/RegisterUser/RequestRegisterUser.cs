namespace MarketPro.Application.Services.Users.Commands.RegisterUser
{
    public class RequestRegisterUser
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public List<RolesInRequestRegisterDto>  RolesInRegister { get; set; }
    }
}
