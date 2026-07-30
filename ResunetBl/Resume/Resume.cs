using System;
using Resunet.DAL;
using Resunet.DAL.Models;

namespace Resunet.BL.Resume
{
	public class Resume: IResume
	{
        protected readonly IProfileDAL profileDAL;

		public Resume(IProfileDAL profileDAL)
		{
            this.profileDAL = profileDAL;
		}

        public async Task<IEnumerable<ProfileModel>> Search(int top)
        {
            return await profileDAL.Search(top);
        }

        async Task<ProfileModel> IResume.Get(int profileId)
        {
            return await profileDAL.GetByProfileId(profileId);
        }
    }
}

