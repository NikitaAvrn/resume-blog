using System;
using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public class ProfileDAL: IProfileDAL
	{
        public async Task<int> Add(ProfileModel profile)
        {
            string sql = @"
                INSERT INTO Profile (UserId, ProfileName, Firstname, LastName, ProfileImage, ProfileStatus)
                VALUES (@UserId, @ProfileName, @Firstname, @LastName, @ProfileImage, @ProfileStatus) RETURNING ProfileId;";
            var result = await DbHelper.QuerySingleAsync<int>(sql, profile);
            return result;
        }

        public async Task<IEnumerable <ProfileModel>> Get(int userId)
        {
            string sql = @"
                SELECT ProfileId, UserId, ProfileName, Firstname, LastName, ProfileImage, ProfileStatus
                FROM Profile
                WHERE UserId = @id";
            return await DbHelper.QueryAsync<ProfileModel>(sql, new { id = userId });
        }

        public async Task<ProfileModel> GetByProfileId(int profileId)
        {
            string sql = @"
                SELECT ProfileId, UserId, ProfileName, Firstname, LastName, ProfileImage, ProfileStatus
                FROM Profile
                WHERE ProfileId = @id";
            return await DbHelper.QuerySingleAsync<ProfileModel>(sql, new { id = profileId }) ?? new ProfileModel();
        }

        public async Task<int?> Update(ProfileModel profile)
        {
            string sql = @"
                UPDATE Profile
                SET ProfileName = @ProfileName,
                    FirstName = @FirstName,
                    LastName = @LastName,
                    ProfileImage = @ProfileImage,
                    ProfileStatus = @ProfileStatus
                WHERE ProfileId = @ProfileId";
            return await DbHelper.ExecuteAsync(sql, profile);
        }

        public async Task<IEnumerable<ProfileModel>> Search(int top)
        {
            string sql = @"
                SELECT ProfileId, UserId, ProfileName, Firstname, LastName, ProfileImage, ProfileStatus
                FROM Profile
                WHERE ProfileStatus = @profileStatus
                ORDER BY 1 DESC
                LIMIT @top";
            return await DbHelper.QueryAsync<ProfileModel>(sql, new { top = top, profileStatus = ProfileStatusEnum.Public });
        }
    }
}

