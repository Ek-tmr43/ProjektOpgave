using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class EventFullyBookedException : Exception
    {
        public EventFullyBookedException ( string message) : base (message)
        {

        }
    }
}
