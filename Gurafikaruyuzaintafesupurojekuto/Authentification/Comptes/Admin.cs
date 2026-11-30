using System;
using System.Collections.Generic;
using System.Text;

namespace Authentification.Comptes
{
    public class Admin : IEntite
    {
        public bool IsAdmin => true;
    }
}
