using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class MemberAlreadyExistsException : Exception
    {
        public MemberAlreadyExistsException(string message) : base(message)
        {
        }
    }
}
