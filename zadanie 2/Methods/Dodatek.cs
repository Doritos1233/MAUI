using System;
using System.Collections.Generic;
using System.Text;

namespace Kino.Methods
{
    public class Dodatek
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Dodatek(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
}
