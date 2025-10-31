using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class Review
    {
        public string IdReview { get; set; }
        public string IdAcc { get; set; }
        public string IdPro { get; set; }
        public double RatingValue { get; set; }
        public string Comment { get; set; }

        public virtual Account IdAccNavigation { get; set; }
        public virtual Product IdProNavigation { get; set; }
    }
}
