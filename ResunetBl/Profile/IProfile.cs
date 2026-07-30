using System;
using Resunet.DAL.Models;

namespace Resunet.BL.Profile
{
	public interface IProfile
	{
        Task<IEnumerable<ProfileModel>> Get(int userId);
         
        Task<int> AddOrUpdate(ProfileModel profile);

        Task<IEnumerable<ProfileSkillModel>> GetProfileSkills(int profileId);

        Task AddProfileSkill(ProfileSkillModel model);
    }
}

