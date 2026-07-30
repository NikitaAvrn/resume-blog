using System;
using Microsoft.AspNetCore.Http;
using Resunet.BL.Auth;
using Resunet.BL.Profile;
using Resunet.BL.General;
using Resunet.Deps;
using Resunet.DAL;

namespace Resutest.Helpers
{
	public class BaseTest
	{
        protected IAuthDAL authDAL = new AuthDAL();
        protected IEncrypt encrypt = new Encrypt();
        protected IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
		protected IWebCookie webCookie;
		protected IAuth authBL;
		protected IDbSessionDAL sessionDAL = new DbSessionDAL();
		protected IDbSession dbSession;
        protected IUserTokenDAL userTokenDAL = new UserTokenDAL();
		protected ICurrentUser currentUser;
		protected IProfileDAL profileDAL = new ProfileDAL();
		protected ISkillDAL skillDAL = new SkillDAL();
		protected IProfile profile;

        public BaseTest()
		{
			profile = new Profile(profileDAL, skillDAL);
            webCookie = new TestCookie();
            dbSession = new DbSession(sessionDAL, webCookie);
			currentUser = new CurrentUser(webCookie, dbSession, userTokenDAL, profileDAL);
			authBL = new Auth(authDAL, encrypt, userTokenDAL, dbSession, webCookie);
		}
	}
}

