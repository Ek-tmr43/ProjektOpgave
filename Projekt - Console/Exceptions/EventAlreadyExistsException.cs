using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class EventAlreadyExistsException : Exception
    {
        public EventAlreadyExistsException(string message): base (message)
        {
           
        }
    }
}
