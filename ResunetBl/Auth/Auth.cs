using System;
using Resunet.DAL.Models;
using Resunet.DAL;
using System.ComponentModel.DataAnnotations;
using Resunet.BL.General;

namespace Resunet.BL.Auth
{
    public class Auth : IAuth
    {
        private readonly IAuthDAL authDAL;
        private readonly IEncrypt encrypt;
        private readonly IWebCookie webCookie;
        private readonly IDbSession dbSession;
        private readonly IUserTokenDAL userTokenDAL;

        public Auth(IAuthDAL authDAL,
            IEncrypt encrypt,
            IUserTokenDAL userTokenDAL,
            IDbSession dbSession,
            IWebCookie webCookie)
        {
            this.authDAL = authDAL;
            this.encrypt = encrypt;
            this.userTokenDAL = userTokenDAL;
            this.dbSession = dbSession;
            this.webCookie = webCookie;
        }

        public async Task<int> CreateUser(UserModel user)
        {
            user.Salt = Guid.NewGuid().ToString();
            user.Password = encrypt.HashPassword(user.Password, user.Salt);
            int id = await authDAL.CreateUser(user);
            await Login(id);
            return id;
        }

        public async Task<int> Authenticate(string email, string password, bool rememberMe)
        {
            var user = await authDAL.GetUser(email);
            if (user.UserId == null)
                throw new AuthorizationException();
            if (user.Password == encrypt.HashPassword(password, user.Salt))
            {
                await  Login(user.UserId ?? 0);

                if (rememberMe)
                {
                    Guid tokenId = await userTokenDAL.Create(user.UserId ?? 0);
                    webCookie.AddSecure(AuthConstants.RememberMe, tokenId.ToString(), AuthConstants.RememberMeDays);
                }

                return user.UserId ?? 0;
            }
            throw new AuthorizationException();
        }

        public async Task Login(int id)
        {
            await dbSession.SetUserId(id);
        }

        public async Task ValidateEmail(string email)
        {
            var user = await authDAL.GetUser(email);
            if (user.UserId != null)
                throw new DuplicateEmailException();
        }

        public async Task Register(UserModel user)
        {
            using (var scope = Helpers.CreateTransactionScope())
            {
                await  dbSession.Lock();
                await ValidateEmail(user.Email);
                await CreateUser(user);
                scope.Complete();
            }
        }
    }
}