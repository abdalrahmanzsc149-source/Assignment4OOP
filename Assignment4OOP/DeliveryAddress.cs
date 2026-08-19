using System;
using System.Collections.Generic;
using System.Text;
namespace Assignment4OOP
{
    public class DeliveryAddress
    {
        public string Country { get; set; }
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string country, string city, string street)
        {
            Country = country;
            City = city;
            Street = street;
        }

        public override string ToString()
        {
            return Country + ", " + City + ", " + Street;
        }
    }
}