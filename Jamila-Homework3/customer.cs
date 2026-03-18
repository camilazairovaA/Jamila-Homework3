using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_Homework3
{
    class Customer : User

    {
        private double balance;
        public double Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Balance cannot be negative");
                }
                else
                {
                    balance = value;
                }
            }
        }
    }
}
