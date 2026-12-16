using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class MemberNotFoundException : Exception
    {
        public MemberNotFoundException(string message) : base (message)
        {

        }
    }
}
