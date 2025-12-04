using MarketPro.Application.Interfaces.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketPro.Application.Services.Users.Queries.GetUsers
{
    public interface IGetUserService
    {
        List<GetUserDto> Exsecute(string SearchKey, int Page = 1);
    }

    public class GetUserService : IGetUserService
    {
        private readonly IDataBaseContext _context;

        public GetUserService(IDataBaseContext context)
        {
           _context = context; 
        }
        public List<GetUserDto> Exsecute(string SearchKey, int Page = 1)
        {
            var users = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(SearchKey))
            {
                users = users.Where(p => p.Name.Contains(SearchKey) && p.Email.Contains(SearchKey));
            }
            return null;
        }
    }

    public class GetUserDto
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }
    }
}
