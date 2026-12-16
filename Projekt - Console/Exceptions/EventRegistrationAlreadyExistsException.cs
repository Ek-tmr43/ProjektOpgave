using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class EventRegistrationAlreadyExistsException : Exception
    {
        public EventRegistrationAlreadyExistsException ( string message): base (message)
        {

        }
    }
}
