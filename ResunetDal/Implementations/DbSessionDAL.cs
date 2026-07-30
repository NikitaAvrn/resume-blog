using System;
using Dapper;
using Npgsql;
using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public class DbSessionDAL: IDbSessionDAL
    {
        public async Task<int?> Create(SessionModel model)
        {
            string sql = @"INSERT INTO DbSession (DbSessionId, SessionData, Created, LastAccess, UserId)
                           VALUES (@DbSessionId, @SessionData, @Created, @LastAccess, @UserId)";
            return await DbHelper.ExecuteAsync(sql, model);
        }

        public async Task<SessionModel?> Get(Guid sessionId)
        {
            string sql = @"SELECT DbSessionId, SessionData, Created, LastAccess, UserId
                           FROM DbSession
                           WHERE DbSessionId = @sessionId";
            return await DbHelper.QuerySingleAsync<SessionModel>(sql, new { sessionId = sessionId });
        }

        public async Task Lock(Guid sessionId)
        {
            string sql = @"SELECT DbSessionId FROM DbSession WHERE DbSessionId = @sessionId FOR UPDATE";
            await DbHelper.QuerySingleAsync<SessionModel>(sql, new { sessionId = sessionId });
        }

        public async Task<int?> Update(Guid dbSessionId, string sessionData)
        {
            string sql = @"UPDATE DbSession
                           SET SessionData = @sessionData
                           WHERE DbSessionId = @dbSessionId";
            return await DbHelper.ExecuteAsync(sql, new { sessionData = sessionData, dbSessionId = dbSessionId });
        }

        public async Task<int?> Extend(Guid dbSessionId)
        {
            string sql = @"UPDATE DbSession
                           SET LastAccess = @lastAccess
                           WHERE DbSessionId = @dbSessionId";
            return await DbHelper.ExecuteAsync(sql, new { dbSessionId = dbSessionId, lastAccess = DateTime.Now });
        }
    }
}

