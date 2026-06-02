using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class Address
    {
        public string Street  { get; }
        public string City { get; }

        public Address(string street, string city)
        {
            Street = street;
            City = city;
        }
    }
}
