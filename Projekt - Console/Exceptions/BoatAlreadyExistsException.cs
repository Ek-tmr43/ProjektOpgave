using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class BoatAlreadyExistsException : Exception
    {
        public BoatAlreadyExistsException(string message) : base(message)
        {

        }
    }
}
