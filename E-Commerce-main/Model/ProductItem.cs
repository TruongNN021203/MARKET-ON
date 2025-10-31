using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class ProductItem
    {
        public ProductItem()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        public string IdProItem { get; set; }
        public string IdPro { get; set; }
        public int Quantity { get; set; }
        public string ProImg { get; set; }
        public double ProPrice { get; set; }

        public virtual Product IdProNavigation { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
