using System;
using System.Text.Json;
using System.Transactions;
using Resutest.Helpers;

namespace Resutest
{
	public class SessionTest: BaseTest
	{
		[Test]
		[NonParallelizable]
		public async Task CreateSessionTest()
		{
			using (TransactionScope scope = Helper.CreateTransactionScope())
			{
				((TestCookie)this.webCookie).Clear();
				this.dbSession.ResetSessionCache();
				var session = await this.dbSession.Get();
				var dbSession = await this.sessionDAL.Get(session.DbSessionId);

				Assert.NotNull(dbSession, "Session shoule not be null");
				Assert.That(dbSession.DbSessionId, Is.EqualTo(session.DbSessionId));

                var session2 = await this.dbSession.Get();
                Assert.That(dbSession.DbSessionId, Is.EqualTo(session.DbSessionId));
            }
		}

		[Test]
		[NonParallelizable]
		public async Task CreateAuthorizedSessionTes()
		{
			using (TransactionScope scope = Helper.CreateTransactionScope())
			{
                ((TestCookie)this.webCookie).Clear();
                this.dbSession.ResetSessionCache();
                var session = await this.dbSession.Get();
                await this.dbSession.SetUserId(10);
                var dbSession = await this.sessionDAL.Get(session.DbSessionId);

                Assert.NotNull(dbSession, "Session shoule not be null");
                Assert.That(dbSession.UserId, Is.EqualTo(10));
                Assert.That(dbSession.DbSessionId, Is.EqualTo(session.DbSessionId));

                var session2 = await this.dbSession.Get();
                Assert.That(dbSession.DbSessionId, Is.EqualTo(session.DbSessionId));

				int? userId = await this.currentUser.GetCurrentUserId();
				Assert.That(userId, Is.EqualTo(10));
            }
        }

        [Test]
        [NonParallelizable]
        public async Task AddValueTest()
        {
            using (TransactionScope scope = Helper.CreateTransactionScope())
            {
                ((TestCookie)this.webCookie).Clear();
                this.dbSession.ResetSessionCache();
                var session = await this.dbSession.Get();
                this.dbSession.AddValue("Test", "TestValue");
                await this.dbSession.UpdateSessionData();
                Assert.That(this.dbSession.GetValueDef("Test", ""), Is.EqualTo("TestValue"));
                await this.dbSession.SetUserId(10);
                var dbSession = await this.sessionDAL.Get(session.DbSessionId);
                var sessionData = JsonSerializer.Deserialize<Dictionary<string, object>>(dbSession?.SessionData ?? "");
                Assert.IsTrue(sessionData?.ContainsKey("Test"));
                Assert.That(sessionData?["Test"].ToString(), Is.EqualTo("TestValue"));
                this.dbSession.ResetSessionCache();
                session = await this.dbSession.Get();
                Assert.That(this.dbSession.GetValueDef("Test", "").ToString(), Is.EqualTo("TestValue"));
            }
        }

        [Test]
        [NonParallelizable]
        public async Task UpdateValueTest()
        {
            using (TransactionScope scope = Helper.CreateTransactionScope())
            {
                ((TestCookie)this.webCookie).Clear();
                this.dbSession.ResetSessionCache();
                var session = await this.dbSession.Get();
                this.dbSession.AddValue("Test", "TestValue");
                Assert.That(this.dbSession.GetValueDef("Test", ""), Is.EqualTo("TestValue"));
                this.dbSession.AddValue("Test", "UpdateTestValue");
                Assert.That(this.dbSession.GetValueDef("Test", ""), Is.EqualTo("UpdateTestValue"));
                await this.dbSession.UpdateSessionData();
                this.dbSession.ResetSessionCache();
                session = await this.dbSession.Get();
                Assert.That(this.dbSession.GetValueDef("Test", "").ToString(), Is.EqualTo("UpdateTestValue"));
            }
        }

        [Test]
        [NonParallelizable]
        public async Task RemoveValueTest()
        {
            using (TransactionScope scope = Helper.CreateTransactionScope())
            {
                ((TestCookie)this.webCookie).Clear();
                this.dbSession.ResetSessionCache();
                var session = await this.dbSession.Get();
                this.dbSession.AddValue("Test", "TestValue");
                await this.dbSession.UpdateSessionData();
                this.dbSession.RemoveValue("Test");
                await this.dbSession.UpdateSessionData();

                this.dbSession.ResetSessionCache();
                session = await this.dbSession.Get();
                Assert.That(this.dbSession.GetValueDef("Test", "DefaultValue").ToString(), Is.EqualTo("DefaultValue"));
            }
        }
    }
}

