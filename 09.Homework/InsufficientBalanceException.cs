using System;
using System.Collections.Generic;
using System.Text;

namespace _09.Homework
{
    internal class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message)
        {
        }

    }
}
