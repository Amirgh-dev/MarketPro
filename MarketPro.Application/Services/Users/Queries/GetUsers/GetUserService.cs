using MarketPro.Application.Interfaces.Context;
using MarketPro.Common;

namespace MarketPro.Application.Services.Users.Queries.GetUsers
{
    public class GetUserService : IGetUserService
    {
        private readonly IDataBaseContext _context;

        public GetUserService(IDataBaseContext context)
        {
           _context = context; 
        }
        public ReslutGetUserDto Exsecute(RequestGetUserDto request)
        {
            var users = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.SearchKey))
            {
                users = users.Where(p => p.Name.Contains(request.SearchKey) && p.Email.Contains(request.SearchKey));
            }

            int rowsCount = 0;
            var userList = users.ToPaged(request.Page, 20, out rowsCount).Select(p => new GetUserDto
            {
                Name = p.Name,
                Email = p.Email,
                Id = p.Id,
            }).ToList();

            return new ReslutGetUserDto
            {
                Rows = rowsCount,
                Users = userList,
            };
        }
    }
}
