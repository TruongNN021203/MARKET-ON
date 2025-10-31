using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class Address
    {
        public Address()
        {
            Orders = new HashSet<Order>();
        }

        public string IdAddress { get; set; }
        public int Number { get; set; }
        public string Street { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string AddressDetail { get; set; }
        public string IdAcc { get; set; }

        public virtual Account IdAccNavigation { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
