using System;
using Resunet.DAL;
using Resunet.DAL.Models;
using Resunet.BL.General;
using System.Text.Json;

namespace Resunet.BL.Auth
{
	public class DbSession: IDbSession
	{
        private readonly IDbSessionDAL sessionDAL;
        private readonly IWebCookie webCookie;

        private SessionModel? sessionModel = null;
        private Dictionary<string, object> sessionData = new Dictionary<string, object>();

		public DbSession(IDbSessionDAL sessionDAL, IWebCookie webCookie)
		{
            this.sessionDAL = sessionDAL;
            this.webCookie = webCookie;
		}

        public async Task<SessionModel> Create()
        {
            var data = new SessionModel()
            {
                DbSessionId = Guid.NewGuid(),
                Created = DateTime.Now,
                LastAccess = DateTime.Now
            };
            await sessionDAL.Create(data);
            return data;
        }

        private void CreateCookie(Guid session)
        {
            this.webCookie.Delete(AuthConstants.SessionCookieName);
            this.webCookie.AddSecure(AuthConstants.SessionCookieName, session.ToString());
        }

        public async Task<SessionModel> Get()
        {
            if (sessionModel != null)
                return sessionModel;

            Guid sessionId;
            var sessionString = this.webCookie.Get(AuthConstants.SessionCookieName);
            if (sessionString != null)
                sessionId = Guid.Parse(sessionString);
            else
                sessionId = Guid.NewGuid();
            
            var data = await this.sessionDAL.Get(sessionId);
            if (data == null)
            {
                data = await this.Create();
                CreateCookie(data.DbSessionId);
            }
            sessionModel = data;
            if (data.SessionData != null)
            {
                sessionData = JsonSerializer.Deserialize<Dictionary<string, object>>(data.SessionData) ?? new Dictionary<string, object>();
            }
            await this.sessionDAL.Extend(data.DbSessionId);
            return data;
        }



        public async Task<int?> GetUserId()
        {
            var data = await this.Get();
            return data.UserId;
        }

        public async Task<bool> IsLoggedIn()
        {
            var data = await this.Get();
            return data.UserId != null;
        }

        public async Task Lock ()
        {
            var data = await this.Get();
            await sessionDAL.Lock(data.DbSessionId);
        }

        public async Task<int> SetUserId(int userId)
        {
            var data = await Get();
            data.UserId = userId;
            data.DbSessionId = Guid.NewGuid();
            CreateCookie(data.DbSessionId);
            data.SessionData = JsonSerializer.Serialize(sessionData);
            return await sessionDAL.Create(data) ?? 0;
        }

        public void ResetSessionCache()
        {
            sessionModel = null;
        }

        public async Task UpdateSessionData()
        {
            if (sessionModel != null)
                await sessionDAL.Update(sessionModel.DbSessionId, JsonSerializer.Serialize(sessionData));
            else
                throw new Exception("Сессия не загружена");
        }

        public void AddValue(string key, object value)
        {
            if (sessionData.ContainsKey(key))
                sessionData[key] = value;
            else
                sessionData.Add(key, value);
        }

        public void RemoveValue(string key)
        {
            if (sessionData.ContainsKey(key))
                sessionData.Remove(key);
        }

        public object GetValueDef(string key, object def)
        {
            if (sessionData.ContainsKey(key))
                return sessionData[key];
            return def;
        }
    }
}

