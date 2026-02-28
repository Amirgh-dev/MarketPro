using MarketPro.Application.Services.Users.Queries.GetRoles;
using MarketPro.Application.Services.Users.Queries.GetUsers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EndPoint.Market.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        private readonly IGetUserService _getUserService;
        private readonly IGetRolesService _getRolesService;

        public UsersController(IGetUserService getUserService, IGetRolesService getRolesService)
        {
            _getUserService = getUserService;
            _getRolesService = getRolesService;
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

        [Area("Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = new SelectList(_getRolesService.Execute().Data, "Id", "Name");
            return View();
        }
    }
}
