namespace MarketPro.Application.Services.Users.Queries.GetUsers
{
    public interface IGetUserService
    {
        List<GetUserDto> Exsecute(RequestGetUserDto request);
    }
}
