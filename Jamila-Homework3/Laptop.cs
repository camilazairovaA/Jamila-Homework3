using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_Homework3
{
    class Laptop : Product
    {

        public int RAM { get; set; }
        public string Processor { get; set; }
        public Laptop(string name, double price, int stock, int ram, string processor) : base(name, price, stock)
        {
            RAM = ram;
            Processor = processor;

        }
    }
}