using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class Product
    {
        public Product()
        {
            MarkPros = new HashSet<MarkPro>();
            ProductItems = new HashSet<ProductItem>();
            Reviews = new HashSet<Review>();
            Wishlists = new HashSet<Wishlist>();
        }

        public string IdPro { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IdCate { get; set; }
        public string IdAcc { get; set; }
        public int StatusPro { get; set; }

        public virtual Account IdAccNavigation { get; set; }
        public virtual Category IdCateNavigation { get; set; }
        public virtual ICollection<MarkPro> MarkPros { get; set; }
        public virtual ICollection<ProductItem> ProductItems { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
