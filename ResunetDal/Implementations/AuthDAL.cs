using System;
using Dapper;
using Npgsql;
using Resunet.DAL.Models;

namespace Resunet.DAL
{
    public class AuthDAL : IAuthDAL
    {
        public async Task<UserModel> GetUser(string email)
        {
            string sql = @"
                    SELECT UserId, Password, Salt, Email, Status
                    FROM AppUser
                    WHERE Email = @email";
            var result = await DbHelper.QuerySingleAsync<UserModel>(sql, new { email = email });
            return result ?? new UserModel();
        }

        public async Task<UserModel> GetUser(int id)
        {
            string sql = @"
                    SELECT UserId, Password, Salt, Email, Status
                    FROM AppUser
                    WHERE UserId = @id";
            var result = await DbHelper.QuerySingleAsync<UserModel>(sql, new { id = id });
            return result ?? new UserModel();
        }

        public async Task<int> CreateUser(UserModel model)
        {
            string sql = @"
                INSERT INTO AppUser (Password, Salt, Email, Status)
                VALUES (@Password, @Salt, @Email, @Status) RETURNING UserId;";
            var result = await DbHelper.QuerySingleAsync<int>(sql, model);
            return result;
        }
    }
}