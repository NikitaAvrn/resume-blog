using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Resunet.BL.Auth;
using Resunet.ViewMapper;
using Resunet.ViewModels;
using Resunet.Middleware;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Resunet.Controllers
{
    [SiteNotAuthorize]
    public class LoginController : Controller
    {
        private readonly IAuth authBL;
        public LoginController(IAuth authBL)
        {
            this.authBL = authBL;
        }

        [HttpGet]
        [Route("/login")]
        public IActionResult Index()
        {
            return View("Index", new LoginViewModel());
        }

        [HttpPost]
        [Route("/login")]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> IndexSave(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await authBL.Authenticate(model.Email!, model.Password!, model.RememberMe);
                    return Redirect("/");
                }
                catch (Resunet.BL.AuthorizationException)
                {
                    ModelState.AddModelError("Email", "Email или Пароль неверен");
                }

            }
            return View("Index", model);
        }
    }
}

