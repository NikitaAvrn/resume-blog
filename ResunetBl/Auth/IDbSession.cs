using System;
using Resunet.DAL.Models;

namespace Resunet.BL.Auth
{
	public interface IDbSession
	{
		Task<SessionModel> Get();

		Task<int> SetUserId(int userId);

		Task<int?> GetUserId();

		Task<bool> IsLoggedIn();

		Task Lock();

		void ResetSessionCache();

		Task UpdateSessionData();

		void AddValue(string key, object value);

		void RemoveValue(string key);

		object GetValueDef(string key, object def);
	}
}

