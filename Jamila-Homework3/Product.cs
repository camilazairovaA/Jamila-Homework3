using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;


class Product
{
    private double price;
    private int stock;
    public string Name { get; set; }

    public double Price
    {
        get { return price; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Sifirdan cox olmalidir");

            }
            else
            {
                price = value;

            }
        }
    }


    public int Stock
    {
        get { return stock; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Stock menfi ola bilmez");
            }
            else
            {
                stock = value;
            }
        }
    }

    public Product(string name, double price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }
}

