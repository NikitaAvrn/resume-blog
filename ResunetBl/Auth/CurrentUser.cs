using System;
using Resunet.BL.General;
using Resunet.BL.Profile;
using Resunet.DAL;
using Resunet.DAL.Models;

namespace Resunet.BL.Auth
{
	public class CurrentUser: ICurrentUser
	{
        //private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IDbSession dbSession;
        private readonly IWebCookie webCookie;
        private readonly IUserTokenDAL userTokenDAL;
        private readonly IProfileDAL profileDAL;

        public CurrentUser(//IHttpContextAccessor httpContextAccessor,
                IWebCookie webCookie,
                IDbSession dbSession,
                IUserTokenDAL userTokenDAL,
                IProfileDAL profileDAL)
		{
            //this.httpContextAccessor = httpContextAccessor;
            this.dbSession = dbSession;
            this.webCookie = webCookie;
            this.userTokenDAL = userTokenDAL;
            this.profileDAL = profileDAL;
		}

        public async Task<int?> GetUserIdByToken( )
        {
            string? tokenCookie = webCookie.Get(AuthConstants.RememberMe);
            if (tokenCookie == null)
                return null;
            Guid? token = Helpers.StringToGuidDef(tokenCookie);
            if (token == null)
                return null;
            int? userId = await userTokenDAL.Get((Guid)token);
            return userId;
        }

        public async Task<bool> IsLoggedIn()
        {
            bool isLoggedIn = await dbSession.IsLoggedIn();
            if (!isLoggedIn)
            {
                int? userId = await GetUserIdByToken();
                if (userId != null)
                {
                    await dbSession.SetUserId((int)userId);
                    isLoggedIn = true; 
                }
            }
            return isLoggedIn;
        }

        public async Task<int?> GetCurrentUserId()
        {
            return await dbSession.GetUserId();
        }

        public async Task<IEnumerable<ProfileModel>> GetProfiles()
        {
            int? userId = await GetCurrentUserId();
            if (userId == null)
                throw new Exception("Пользователь не найден ");
            return await profileDAL.Get((int)userId);
        }
    }
}

