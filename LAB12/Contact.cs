using System;
using System.Windows.Forms;
using System.Drawing;

namespace LAB12
{
    public class Contact
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public Contact()
        {
            Name = "";
            City = "";
            Phone = "";
        }

        public Contact(string name, string city, string phone)
        {
            Name = name;
            City = city;
            Phone = phone;
        }
    }
}
