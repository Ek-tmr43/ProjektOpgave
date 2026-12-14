using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Exceptions
{
    public class BoatMaintenanceAlreadyExistsException:Exception
    {
        public BoatMaintenanceAlreadyExistsException(string message) : base(message)
        {

        }
    }
}
