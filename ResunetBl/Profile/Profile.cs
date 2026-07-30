using System;
using Resunet.DAL;
using Resunet.DAL.Models;

namespace Resunet.BL.Profile
{
	public class Profile: IProfile
	{
        private readonly IProfileDAL profileDAL;
        private readonly ISkillDAL skillDAL;

        public Profile(IProfileDAL profileDAL, ISkillDAL skillDAL)
        {
            this.profileDAL = profileDAL;
            this.skillDAL = skillDAL;
        }

        public async Task<IEnumerable<ProfileModel>> Get(int userId)
        {
            return await profileDAL.Get(userId);
        }

        public async Task<int> AddOrUpdate(ProfileModel profile)
        {
            if (profile.ProfileId == null)
                profile.ProfileId = await profileDAL.Add(profile);
            else
                await profileDAL.Update(profile);
            return (int)profile.ProfileId;
        }

        public async Task<IEnumerable<ProfileSkillModel>> GetProfileSkills(int profileId)
        {
            return await this.skillDAL.GetProfileSkills(profileId);
        }

        public async Task AddProfileSkill(ProfileSkillModel profileSkillModel)
        {
            var skill = await this.skillDAL.Get(profileSkillModel.SkillName);
            if (skill == null || skill.SkillId == null)
                profileSkillModel.SkillId = await this.skillDAL.Create(profileSkillModel.SkillName) ?? 0;
            else
                profileSkillModel.SkillId = skill.SkillId ?? 0;
            await this.skillDAL.AddProfileSkill(profileSkillModel);
        }
    }
}