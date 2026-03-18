using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_Homework3
{
        class Order
        {
            public Customer Customer { get; set; }
            public Product Product { get; set; }

            private int quantity;

            public int Quantity
            {
                get { return quantity; }
                set
                {
                    if (value <= 0)
                    {
                        Console.WriteLine("Quantity must be greater than 0");
                    }
                    else if (Product != null && value > Product.Stock)
                    {
                        Console.WriteLine("Not enough stock");
                    }
                    else
                    {
                        quantity = value;
                        Product.Stock -= value; 
                    }
                }
            }

            public double TotalPrice
            {
                get
                {
                    return Product.Price * quantity;
                }
            }
        }
    }
}
