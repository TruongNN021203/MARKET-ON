using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class Account
    {
        public Account()
        {
            Addresses = new HashSet<Address>();
            MarkPros = new HashSet<MarkPro>();
            Messages = new HashSet<Message>();
            Orders = new HashSet<Order>();
            Products = new HashSet<Product>();
            Reviews = new HashSet<Review>();
            RoomChats = new HashSet<RoomChat>();
            ShoppingCarts = new HashSet<ShoppingCart>();
        }

        public string IdAcc { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int Status { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int Gender { get; set; }
        public DateTime Birthday { get; set; }
        public int IsAdmin { get; set; }
        public int IsSeller { get; set; }
        public DateTime DateCreate { get; set; }
        public DateTime LastLogin { get; set; }
        public DateTime? DeactivationDate { get; set; }

        public virtual ICollection<Address> Addresses { get; set; }
        public virtual ICollection<MarkPro> MarkPros { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<RoomChat> RoomChats { get; set; }
        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; }
    }
}
