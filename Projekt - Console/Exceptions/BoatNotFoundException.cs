using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class BoatNotFoundException:Exception
    {
        public BoatNotFoundException(string message) : base(message)
        {

        }
    }
}
