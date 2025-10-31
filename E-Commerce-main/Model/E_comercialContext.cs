using System;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class E_comercialContext : DbContext
    {
        public E_comercialContext()
        {
        }

        public E_comercialContext(DbContextOptions<E_comercialContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Address> Addresses { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<MarkPro> MarkPros { get; set; }
        public virtual DbSet<Message> Messages { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductItem> ProductItems { get; set; }
        public virtual DbSet<Review> Reviews { get; set; }
        public virtual DbSet<RoomChat> RoomChats { get; set; }
        public virtual DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public virtual DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public virtual DbSet<GetAccountMonthAndYear> GetAccountMonthAndYears { get; set; }
        public virtual DbSet<Voucher> Vouchers { get; set; }
        public virtual DbSet<Wishlist> Wishlists { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=tcp:thanhthu.database.windows.net,1433;Initial Catalog=E-Commerce;Persist Security Info=False;User ID=thanhthu;Password=Haha123@;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
            }

        }

         public IQueryable<GetAccountMonthAndYear> CallGetAccountBuyer(int year)
        {
            var parameters = new SqlParameter("@Year", year);
            return this.GetAccountMonthAndYears.FromSqlRaw("EXECUTE dbo.GetAccountBuyerCountByYear @Year", parameters);
        }
        public IQueryable<GetAccountMonthAndYear> CallGetAccountSeller(int year)
        {
            var parameters = new SqlParameter("@Year", year);
            return GetAccountMonthAndYears.FromSqlRaw("EXECUTE dbo.GetAccountSellerCountByYear @Year", parameters);
        }
        public IQueryable<GetAccountMonthAndYear> CallGetAccountDisable(int year)
        {
            var parameters = new SqlParameter("@Year", year);
            return GetAccountMonthAndYears.FromSqlRaw("EXECUTE dbo.GetAccountDisableByYear @Year", parameters);
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<GetAccountMonthAndYear>(entity => {
                entity.HasNoKey();
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.IdAcc);

                entity.ToTable("account");

                entity.Property(e => e.IdAcc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.Birthday)
                    .HasColumnType("datetime")
                    .HasColumnName("birthday");

                entity.Property(e => e.DateCreate)
                    .HasColumnType("datetime")
                    .HasColumnName("date_create");

                entity.Property(e => e.DeactivationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("deactivation_date");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("email");

                entity.Property(e => e.Fullname)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fullname");

                entity.Property(e => e.Gender).HasColumnName("gender");

                entity.Property(e => e.IsAdmin).HasColumnName("is_admin");

                entity.Property(e => e.IsSeller).HasColumnName("is_seller");

                entity.Property(e => e.LastLogin)
                    .HasColumnType("datetime")
                    .HasColumnName("last_login");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("password");

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("phone");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(e => e.IdAddress);

                entity.ToTable("address");

                entity.Property(e => e.IdAddress)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_address");

                entity.Property(e => e.AddressDetail)
                    .HasMaxLength(500)
                    .HasColumnName("address_detail");

                entity.Property(e => e.City)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("city");

                entity.Property(e => e.District)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("district");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.Number).HasColumnName("number");

                entity.Property(e => e.Street)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("street");

                entity.Property(e => e.Ward)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("ward");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.Addresses)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_address_account");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.IdCate);

                entity.ToTable("category");

                entity.Property(e => e.IdCate)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_cate");

                entity.Property(e => e.NameCate)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("name_cate");
            });

            modelBuilder.Entity<MarkPro>(entity =>
            {
                entity.HasKey(e => e.IdMark);

                entity.ToTable("mark_pro");

                entity.Property(e => e.IdMark)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_mark");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.IdPro)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.MarkPros)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_mark_pro_account");

                entity.HasOne(d => d.IdProNavigation)
                    .WithMany(p => p.MarkPros)
                    .HasForeignKey(d => d.IdPro)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_mark_pro_product");
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(e => e.IdMessage)
                    .HasName("PK__messages__460F3CF43068CFE2");

                entity.ToTable("messages");

                entity.Property(e => e.IdMessage)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_message");

                entity.Property(e => e.Content)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasColumnName("content");

                entity.Property(e => e.FromIdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("from_id_acc");

                entity.Property(e => e.Timestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("timestamp");

                entity.Property(e => e.ToRoomId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("to_room_Id");

                entity.HasOne(d => d.FromIdAccNavigation)
                    .WithMany(p => p.Messages)
                    .HasForeignKey(d => d.FromIdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__messages__from_i__2BC97F7C");

                entity.HasOne(d => d.ToRoom)
                    .WithMany(p => p.Messages)
                    .HasForeignKey(d => d.ToRoomId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__messages__to_roo__2CBDA3B5");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.IdOrder)
                    .HasName("PK_shop_order");

                entity.ToTable("order");

                entity.Property(e => e.IdOrder)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_order");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.IdAddress)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_address");

                entity.Property(e => e.OrderDate)
                    .HasColumnType("datetime")
                    .HasColumnName("order_date");

                entity.Property(e => e.OrderStatus).HasColumnName("order_status");

                entity.Property(e => e.OrderTotal).HasColumnName("order_total");

                entity.Property(e => e.PaymentMethodId).HasColumnName("payment_method_id");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_order_account");

                entity.HasOne(d => d.IdAddressNavigation)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.IdAddress)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_shop_order_address");
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.HasKey(e => e.IdOrderDetail)
                    .HasName("PK_order_line");

                entity.ToTable("order_detail");

                entity.Property(e => e.IdOrderDetail)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_order_detail");

                entity.Property(e => e.IdOrder)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_order");

                entity.Property(e => e.IdProItem)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro_item");

                entity.Property(e => e.OrderTotal).HasColumnName("order_total");

                entity.Property(e => e.Price).HasColumnName("price");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.HasOne(d => d.IdOrderNavigation)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.IdOrder)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_order_line_shop_order");

                entity.HasOne(d => d.IdProItemNavigation)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.IdProItem)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_order_detail_product_item");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.IdPro);

                entity.ToTable("product");

                entity.Property(e => e.IdPro)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnName("description");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.IdCate)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_cate");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("name");

                entity.Property(e => e.StatusPro).HasColumnName("status_pro");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_product_account");

                entity.HasOne(d => d.IdCateNavigation)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.IdCate)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_product_category");
            });

            modelBuilder.Entity<ProductItem>(entity =>
            {
                entity.HasKey(e => e.IdProItem);

                entity.ToTable("product_item");

                entity.Property(e => e.IdProItem)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro_item");

                entity.Property(e => e.IdPro)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro");

                entity.Property(e => e.ProImg)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_img");

                entity.Property(e => e.ProPrice).HasColumnName("pro_price");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.HasOne(d => d.IdProNavigation)
                    .WithMany(p => p.ProductItems)
                    .HasForeignKey(d => d.IdPro)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_product_item_product");
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.IdReview);

                entity.ToTable("review");

                entity.Property(e => e.IdReview)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_review");

                entity.Property(e => e.Comment)
                    .HasMaxLength(500)
                    .HasColumnName("comment");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.IdPro)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro");

                entity.Property(e => e.RatingValue).HasColumnName("rating_value");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_review_account");

                entity.HasOne(d => d.IdProNavigation)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(d => d.IdPro)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_review_product");
            });

            modelBuilder.Entity<RoomChat>(entity =>
            {
                entity.HasKey(e => e.IdRoom)
                    .HasName("PK__room_cha__3D497891DA28634D");

                entity.ToTable("room_chat");

                entity.Property(e => e.IdRoom)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_room");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.Property(e => e.RoomName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("room_name");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.RoomChats)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_room_chat_acc");
            });

            modelBuilder.Entity<ShoppingCart>(entity =>
            {
                entity.HasKey(e => e.IdCart);

                entity.ToTable("shopping_cart");

                entity.Property(e => e.IdCart)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_cart");

                entity.Property(e => e.IdAcc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_acc");

                entity.HasOne(d => d.IdAccNavigation)
                    .WithMany(p => p.ShoppingCarts)
                    .HasForeignKey(d => d.IdAcc)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_shopping_cart_account");
            });

            modelBuilder.Entity<ShoppingCartItem>(entity =>
            {
                entity.HasKey(e => e.IdCartItem);

                entity.ToTable("shopping_cart_item");

                entity.Property(e => e.IdCartItem)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_cart_item");

                entity.Property(e => e.IdCart)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_cart");

                entity.Property(e => e.IdProItem)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro_item");

                entity.Property(e => e.Price).HasColumnName("price");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.HasOne(d => d.IdCartNavigation)
                    .WithMany(p => p.ShoppingCartItems)
                    .HasForeignKey(d => d.IdCart)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_shopping_cart_item_shopping_cart");
            });

            modelBuilder.Entity<Voucher>(entity =>
            {
                entity.ToTable("voucher");

                entity.HasIndex(e => e.PromotionCode, "UQ__voucher__888755056DDE6B48")
                    .IsUnique();

                entity.Property(e => e.VoucherId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("voucher_id");

                entity.Property(e => e.DeleteStatus).HasColumnName("delete_status");

                entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount");

                entity.Property(e => e.DiscountType).HasColumnName("discount_type");

                entity.Property(e => e.EndDate)
                    .HasColumnType("date")
                    .HasColumnName("end_date");

                entity.Property(e => e.MaxiValue).HasColumnName("maxi_value");

                entity.Property(e => e.MinValue).HasColumnName("min_value");

                entity.Property(e => e.PromotionCode)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("promotion_code");

                entity.Property(e => e.PromotionName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("promotion_name");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.StartDate)
                    .HasColumnType("date")
                    .HasColumnName("start_date");

                entity.Property(e => e.UsageStatus).HasColumnName("usage_status");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasKey(e => e.IdWishlist);

                entity.ToTable("wishlist");

                entity.Property(e => e.IdWishlist)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_wishlist");

                entity.Property(e => e.IdPro)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("id_pro");

                entity.HasOne(d => d.IdProNavigation)
                    .WithMany(p => p.Wishlists)
                    .HasForeignKey(d => d.IdPro)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_wishlist_product");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
