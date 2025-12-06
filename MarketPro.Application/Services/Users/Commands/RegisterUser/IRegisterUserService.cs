using MarketPro.Common.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketPro.Application.Services.Users.Commands.RegisterUser
{
    public interface IRegisterUserService
    {
        ResultDto<ResultRegisterUserDto> Exsecute(RequestRegisterUser request);
    }
}
