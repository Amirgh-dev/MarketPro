using MarketPro.Application.Services.Users.Queries.GetUsers;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Market.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        private readonly IGetUserService _getUserService;

        public UsersController(IGetUserService getUserService)
        {
            _getUserService = getUserService;
        }

        [Area("Admin")]
        public IActionResult Index(string searchKey, int page)
        {
            return View(_getUserService.Exsecute(new RequestGetUserDto
            {
                SearchKey = searchKey,
                Page = page
            }));
        }
    }
}
