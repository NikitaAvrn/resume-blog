using System;
using System.Transactions;
using Resutest.Helpers;

namespace Resutest
{
	public class TokenTest: BaseTest
	{
		[Test]
		public async Task BaseTokenTest()
		{
            using (TransactionScope scope = Helper.CreateTransactionScope())
			{
				var tokenId = await this.userTokenDAL.Create(10);
				var userId = await this.userTokenDAL.Get(tokenId);
				Assert.That(userId, Is.EqualTo(10));
			}

        }
	}
}

