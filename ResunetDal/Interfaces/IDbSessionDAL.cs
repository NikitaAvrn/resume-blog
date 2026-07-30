using System;
using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public interface IDbSessionDAL
	{
		Task<SessionModel?> Get(Guid sessionId);
        Task<int?> Update(Guid dbSessionId, string sessionData);
        Task<int?> Extend(Guid dbSessionId);
        Task<int?> Create(SessionModel model);
        Task Lock(Guid sessionId);
    }
}

