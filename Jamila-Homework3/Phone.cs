using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_Homework3
{
    class Phone : Product
    {
        public string Brand { get; set; }
        public int Storage { get; set; }
        public Phone(string name, double price, int stock, string brand, int storage) : base(name, price, stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
            Brand = brand;
            Storage = storage;


        }
    }
}
