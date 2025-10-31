using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class MarkPro
    {
        public string IdMark { get; set; }
        public string IdPro { get; set; }
        public string IdAcc { get; set; }

        public virtual Account IdAccNavigation { get; set; }
        public virtual Product IdProNavigation { get; set; }
    }
}
