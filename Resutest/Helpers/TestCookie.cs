using System;
using Resunet.BL.General;

namespace Resutest.Helpers
{
    public class TestCookie : IWebCookie
    {
        Dictionary<string, string> cookie = new Dictionary<string, string>();

        public void Add(string cookieName, string value, int days = 0)
        {
            cookie.Add(cookieName, value);
        }

        public void AddSecure(string cookieName, string value, int days = 0)
        {
            cookie.Add(cookieName, value);
        }

        public void Delete(string cookieName)
        {
            cookie.Remove(cookieName);
        }

        public string? Get(string cookieName)
        {
            if (cookie.ContainsKey(cookieName))
                return cookie[cookieName];
            return null;
        }

        public void Clear()
        {
            cookie.Clear();
        }
    }
}

