using MarketPro.Common.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketPro.Application.Services.Users.Queries.GetRoles
{
    public interface IGetRolesService
    {
        ResultDto<List<RolseDto>> Execute();
    }
}
