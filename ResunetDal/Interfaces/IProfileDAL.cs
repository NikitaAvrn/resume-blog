using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public interface IProfileDAL
	{
		Task<IEnumerable<ProfileModel>> Get(int userId);

        Task<ProfileModel> GetByProfileId(int profileId);

        Task<int> Add(ProfileModel profile);

        Task<int?> Update(ProfileModel profile);

        Task<IEnumerable<ProfileModel>> Search(int top);
    }
}

