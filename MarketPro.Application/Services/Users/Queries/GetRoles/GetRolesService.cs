using MarketPro.Application.Interfaces.Context;
using MarketPro.Common.Dto;

namespace MarketPro.Application.Services.Users.Queries.GetRoles
{
    public class GetRolesService : IGetRolesService
    {
        private readonly IDataBaseContext _context;

        public GetRolesService(IDataBaseContext context)
        {
            _context = context;
        }

        public ResultDto<List<RolseDto>> Execute()
        {
            var rolse = _context.Roles.ToList().Select(p => new RolseDto
            {
                Id = p.Id,
                Name = p.Name,

            }).ToList();

            return new ResultDto<List<RolseDto>>()
            {
                Data = rolse,
                IsSuccess = true,
                Message = "",
            };
        }
    }
}
