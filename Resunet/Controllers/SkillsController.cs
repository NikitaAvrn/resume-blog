using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Resunet.BL.Auth;
using Resunet.BL.Profile;
using Resunet.DAL.Models;
using Resunet.Middleware;
using Resunet.ViewMapper;
using Resunet.ViewModels;

namespace Resunet.Controllers
{
    [SiteAuthorize]
    public class SkillsController : Controller
    {
        private readonly ISkill skill;
        private readonly IProfile profile;
        private readonly ICurrentUser currentUser;

        public SkillsController(ISkill skill, IProfile profile, ICurrentUser currentUser)
        {
            this.currentUser = currentUser;
            this.profile = profile;
            this.skill = skill;
        }

        [HttpGet]
        public async Task<IActionResult> My()
        {
            var profiles = await this.currentUser.GetProfiles();
            var skills = await this.profile.GetProfileSkills(profiles.FirstOrDefault()?.ProfileId ?? 0);
            return new JsonResult(skills.Select(m => new SkillViewModel { Name = m.SkillName, Level = m.Level }));
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody]SkillViewModel skill)
        {
            var profiles = await this.currentUser.GetProfiles();
            ProfileSkillModel profileSkillModel = SkillMapper.MapSkillViewModelToProfileSkillModel(skill);
            profileSkillModel.ProfileId = profiles.FirstOrDefault()?.ProfileId ?? 0;
            await this.profile.AddProfileSkill(profileSkillModel);
            return Ok();
        }

        [HttpGet]
        [Route("/skills/search/{search}")]
        public async Task<IActionResult> Search(string search)
        {
            var skills = await this.skill.Search(5, search);
            return new JsonResult(skills?.Select(m => m.SkillName).ToList());
        }
    }
}

