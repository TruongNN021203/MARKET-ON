using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class Wishlist
    {
        public string IdWishlist { get; set; }
        public string IdPro { get; set; }

        public virtual Product IdProNavigation { get; set; }
    }
}
