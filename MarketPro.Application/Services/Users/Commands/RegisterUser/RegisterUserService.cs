using MarketPro.Application.Interfaces.Context;
using MarketPro.Common.Dto;
using MarketPro.Domain.Entities.Users;

namespace MarketPro.Application.Services.Users.Commands.RegisterUser
{
    public class RegisterUserService : IRegisterUserService
    {
        private readonly IDataBaseContext _context;
        public RegisterUserService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<ResultRegisterUserDto> Exsecute(RequestRegisterUser request)
        {
            User user = new User()
            {
                Email = request.Email,
                Name = request.Name,
            };
            List<UserInRole> userInRoles = new List<UserInRole>();
            foreach (var item in request.RolesInRegister)
            {
                var roles = _context.Roles.Find(item.Id);
                userInRoles.Add(new UserInRole
                {
                    Role = roles,
                    RoleId = roles.Id,
                    User = user,
                    UserId = user.Id,
                }); 
            }
            user.UserInRoles = userInRoles;
            _context.Users.Add(user);
            _context.SaveChanges();

            return new ResultDto<ResultRegisterUserDto>()
            {
                Data = new ResultRegisterUserDto()
                {
                    UserId = user.Id,
                },
                IsSuccess = true,
                Message="ثبت نام کاربر انجام شد",
            };
        }
    }
}
