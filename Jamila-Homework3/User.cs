using System;
using System.Collections.Generic;
using System.Text;

class User
{
    private string email;
    public string Name { get; set; }
    public string Email
    {
        get { return email; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Email cannot be empty");
            }
            else
            {
                email = value;
            }
        }
    }
}

