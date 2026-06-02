using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class PersonInfo
    {
        public string Name { get; }
        public string Phone { get; }
        public Address Address { get; }

        public PersonInfo(string name, string phone, Address address)
        {
            Name = name;
            Phone = phone;
            Address = address;
        }
    }
}
