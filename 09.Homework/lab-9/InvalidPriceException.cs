using System;
using System.Collections.Generic;
using System.Text;

namespace lab_9
{
    public class InvalidPriceException: Exception
    {
        public InvalidPriceException(string message) : base(message)
        {
        }
    }
}
