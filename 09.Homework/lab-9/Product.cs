using System;
using System.Collections.Generic;
using System.Text;

namespace lab_9
{
    public class Product
    {
        public string Name { get; set; }
        private decimal _price;
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value <= 0)
                {
                    throw new InvalidPriceException("Price must be positive.");
                }
                _price = value;
            }
        }
        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
