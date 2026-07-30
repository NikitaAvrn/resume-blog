using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Resunet.BL.Auth;
using Resunet.BL.Data;
using Resunet.Middleware;
using Resunet.ViewMapper;
using Resunet.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Resunet.Controllers
{
    [SiteAuthorize]
    public class ProfilePostController : Controller
    {
        private readonly ICurrentUser currentUser;
        private readonly IPost post;

        public ProfilePostController(ICurrentUser currentUser, IPost post)
        {
            this.currentUser = currentUser;
            this.post = post;
        }

        [HttpGet]
        [Route("/profile/post/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = await this.currentUser.GetCurrentUserId() ?? 0;
            PostViewModel postViewModel = new PostViewModel();
            if (id != 0)
            {
                var postModel = await this.post.Get(id);
                if (postModel == null || postModel.UserId != userId)
                    HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                else
                    postViewModel = PostMapper.MapPostModelToPostViewModel(postModel);
            }
            return View("Edit", postViewModel);
        }
    }
}

