using System;
using System.Transactions;
using Resunet.BL;
using Resutest.Helpers;

namespace Resutest
{
	public class AuthTest: BaseTest
	{
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public async Task AuthRegistrationTest()
        {
            using (TransactionScope scope = Helper.CreateTransactionScope())
            {
                string email = $"{Guid.NewGuid().ToString()}@test.com";

                //create user
                int userId = await authBL.CreateUser(new Resunet.DAL.Models.UserModel()
                    {
                        Email = email,
                        Password = "qwerty12345"
                    }
                );
                Assert.Throws<AuthorizationException>(delegate { authBL.Authenticate("qwerty@asdf.com", "111", false).GetAwaiter().GetResult(); });
                Assert.Throws<AuthorizationException>(delegate { authBL.Authenticate(email, "111", false).GetAwaiter().GetResult(); });
                Assert.Throws<AuthorizationException>(delegate { authBL.Authenticate("qwerty@asdf.com", "qwerty12345", false).GetAwaiter().GetResult(); });
                await  authBL.Authenticate(email, "qwerty12345", false);
            }
        }

        [Test]
        public async Task RememberMeTest()
        {
            using (TransactionScope scope = Helper.CreateTransactionScope())
            {
                string email = Guid.NewGuid().ToString() + "@test.com";

                // create user
                int userId = await authBL.CreateUser(
                    new Resunet.DAL.Models.UserModel()
                    {
                        Email = email,
                        Password = "qwer1234"
                    });

                await authBL.Authenticate(email, "qwer1234", true);

                string? authCookie = this.webCookie.Get(Resunet.BL.Auth.AuthConstants.SessionCookieName);
                Assert.NotNull(authCookie);

                string? rememberMeCookie = this.webCookie.Get(Resunet.BL.Auth.AuthConstants.RememberMe);
                Assert.NotNull(rememberMeCookie);
            }
        }
    }
}

