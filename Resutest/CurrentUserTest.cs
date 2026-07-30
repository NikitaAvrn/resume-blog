using System;
using Resunet.BL;
using System.Transactions;
using Resunet.BL.Auth;
using Resutest.Helpers;

namespace Resutest
{
	public class CurrentUserTest: BaseTest
	{
		[Test]
		public async Task BaseRegistrationTest()
		{
			using (TransactionScope scope = Helper.CreateTransactionScope())
			{
				await CreateAndAuthUser();

				bool isLoggedIn = await currentUser.IsLoggedIn();
				Assert.True(isLoggedIn);

				webCookie.Delete(AuthConstants.SessionCookieName);
				dbSession.ResetSessionCache();

				isLoggedIn = await this.currentUser.IsLoggedIn();
				Assert.True(isLoggedIn);

				webCookie.Delete(AuthConstants.SessionCookieName);
                webCookie.Delete(AuthConstants.RememberMe);
				dbSession.ResetSessionCache();

                isLoggedIn = await currentUser.IsLoggedIn();
                Assert.False(isLoggedIn);
            }
		}

		public async Task<int>CreateAndAuthUser()
		{
			string email = Guid.NewGuid().ToString() + "@test.com";

			int userId = await authBL.CreateUser(new Resunet.DAL.Models.UserModel()
				{
					Email = email,
					Password = "Qwerty!2345"
				}
			);
			return await authBL.Authenticate(email, "Qwerty!2345", true);
		}
	}
}

