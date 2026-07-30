using System;
using Resunet.DAL.Models;
using Resunet.ViewModels;

namespace Resunet.ViewMapper
{
	public class ProfileMapper
	{
		public static ProfileModel MapProfileViewModelToProfileModel(ProfileViewModel model)
		{
            return new ProfileModel()
            {
                ProfileId = model.ProfileId,
                ProfileName = model.ProfileName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                ProfileStatus = model.ProfileStatus
            };
        }

        public static ProfileViewModel MapProfileModelToProfileViewModel(ProfileModel model)
        {
            return new ProfileViewModel()
            {
                ProfileId = model.ProfileId,
                ProfileName = model.ProfileName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                ProfileImage = model.ProfileImage, 
                ProfileStatus = model.ProfileStatus
            };
        }
    }
}

