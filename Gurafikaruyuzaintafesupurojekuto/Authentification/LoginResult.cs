using System;
using System.Collections.Generic;
using System.Text;

namespace Authentification
{
    public struct LoginResult
    {
        public enum ConnectedAs
        {
            Undefined,
            Adherant,
            Admin
        }

        public struct LoginError
        {
            public string Message { get; set; }

            public static implicit operator bool(LoginError le) => string.IsNullOrEmpty(le.Message);
        }

        public ConnectedAs As { get; set; }
        public LoginError Error { get; set; }
    }
}
