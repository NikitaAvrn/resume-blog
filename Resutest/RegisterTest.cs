namespace Resutest;
using System.Transactions;
using Helpers;
using Resunet.BL;

public class RegisterTests: BaseTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public async Task BaseRegistrationTest()
    {
        using (TransactionScope scope = Helper.CreateTransactionScope())
        {
            string email = $"{Guid.NewGuid().ToString()}@test.com";

            //validate
            await authBL.ValidateEmail(email);
            

            //create user
            int userId = await authBL.CreateUser(new Resunet.DAL.Models.UserModel()
                {
                    Email = email,
                    Password = "qwerty12345"
                }
            );
            Assert.Greater(userId, 0);

            //salt
            var userDalResult = await authDAL.GetUser(userId);
            Assert.That(email, Is.EqualTo(userDalResult.Email));
            Assert.NotNull(userDalResult.Salt);

            var userDalByemailResult = await authDAL.GetUser(email);
            Assert.That(email, Is.EqualTo(userDalByemailResult.Email));
            Assert.NotNull(userDalByemailResult.Salt);

            //validate
            Assert.Throws<DuplicateEmailException>(delegate { authBL.ValidateEmail(email).GetAwaiter().GetResult(); });

            //
            string encpassword = encrypt.HashPassword("qwerty12345", userDalByemailResult.Salt);
            Assert.That(userDalByemailResult.Password, Is.EqualTo(encpassword));

            //scope.Complete();
        }
    }
}
