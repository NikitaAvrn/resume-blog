using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Resunet.BL.Auth;
using Resunet.BL.Resume;
using Resunet.DAL.Models;
using Resunet.Middleware;

namespace Resunet.Controllers
{
    public class ResumeController : Controller
    {
        private readonly IResume resume;

        public ResumeController(IResume resume)
        {
            this.resume = resume;
        }

        [HttpGet("/resume/{profileId}")]
        public async Task<IActionResult> Index(int profileId)
        {
            ProfileModel profileModel = await resume.Get(profileId);
            return View(profileModel);
        }
    }
}

