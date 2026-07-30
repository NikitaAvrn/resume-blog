using Microsoft.AspNetCore.Mvc;
using Resunet.ViewModels;
using Resunet.Middleware;
using Resunet.Service;
using Resunet.BL.Auth;
using Resunet.BL.Profile;
using Resunet.ViewMapper;
using Resunet.DAL.Models;

namespace Resunet.Controllers
{
    [SiteAuthorize]
    public class ProfileController : Controller
    {
        private readonly ICurrentUser currentUser;
        private readonly IProfile profile;

        public ProfileController(ICurrentUser currentUser, IProfile profile)
        {
            this.currentUser = currentUser;
            this.profile = profile;
        }

        [HttpGet]
        [Route("/profile")]
        public async Task<IActionResult> Index()
        {
            var profiles = await currentUser.GetProfiles();
            ProfileModel? profileModel = profiles.FirstOrDefault();

            return View(profileModel != null ?
                ProfileMapper.MapProfileModelToProfileViewModel(profileModel) :
                new ProfileViewModel());
        }

        [HttpPost]
        [Route("/profile")]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> SaveIndex(ProfileViewModel model)
        {
            int? userId = await currentUser.GetCurrentUserId();
            if (userId == null)
                throw new Exception("Пользователь не найден");
            var profiles = await profile.Get((int)userId);
            if (model.ProfileId != null && !profiles.Any(m => m.ProfileId == model.ProfileId))
                throw new Exception("Error");

            if (ModelState.IsValid)
            {
                ProfileModel profileModel = ProfileMapper.MapProfileViewModelToProfileModel(model);
                ProfileModel oldProfileModel = profiles.FirstOrDefault(m => m.ProfileId == model.ProfileId) ?? new ProfileModel();
                if (oldProfileModel.ProfileId != 0 && !String.IsNullOrWhiteSpace(oldProfileModel.ProfileImage))
                    profileModel.ProfileImage = oldProfileModel.ProfileImage;
                profileModel.UserId = (int)userId;
                await profile.AddOrUpdate(profileModel);
                return Redirect("/");
            }
            return View("Index", new ProfileViewModel());
        }

        [HttpPost]
        [Route("/profile/upload-image")]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> SaveImage(int? profileId)
        {
            int? userId = await currentUser.GetCurrentUserId();
            if (userId == null)
                throw new Exception("Пользователь не найден");
            var profiles = await profile.Get((int)userId);
            if (profileId != null && !profiles.Any(m => m.ProfileId == profileId))
                throw new Exception("Error");

            if (ModelState.IsValid)
            {
                var imageData = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;
                ProfileModel profileModel = profiles.FirstOrDefault(m => m.ProfileId == profileId) ?? new ProfileModel();
                profileModel.UserId = (int)userId;

                if (imageData != null)
                {
                    WebFile webFile = new WebFile();
                    string filename = webFile.GetWebFilename(imageData.FileName);
                    await webFile.UploadAndResizeImage(imageData.OpenReadStream(), filename, 800, 600);
                    profileModel.ProfileImage = filename;
                    await profile.AddOrUpdate(profileModel);
                }
            }
            return Redirect("/profile");
        }

        [HttpGet]
        [Route("/profile/posts")]
        public async Task<IActionResult> Posts()
        {
            return View("Posts");
        }
    }
}

