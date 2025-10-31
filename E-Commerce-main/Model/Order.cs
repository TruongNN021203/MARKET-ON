using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class Order
    {
        public Order()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        public string IdOrder { get; set; }
        public string IdAcc { get; set; }
        public DateTime OrderDate { get; set; }
        public int PaymentMethodId { get; set; }
        public string IdAddress { get; set; }
        public double OrderTotal { get; set; }
        public int OrderStatus { get; set; }

        public virtual Account IdAccNavigation { get; set; }
        public virtual Address IdAddressNavigation { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
