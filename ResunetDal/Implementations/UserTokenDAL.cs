using System;
using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public class UserTokenDAL: IUserTokenDAL
	{
        public async Task<Guid> Create(int userId)
        {
            Guid tokenId = Guid.NewGuid();
            string sql = @"INSERT INTO UserToken (UserTokenId, UserId, Created)
                            VALUES (@userTokenId, @userId, NOW())";
            await DbHelper.ExecuteAsync(sql, new { userId = userId, userTokenId = tokenId });
            return tokenId;
        }

        public async Task<int?> Get(Guid tokenId)
        {
            string sql = @"SELECT UserId
                           FROM UserToken
                           WHERE UserTokenId = @tokenId";
            return await DbHelper.ExecuteAsync(sql, new { tokenId = tokenId });
        }
    }
}

