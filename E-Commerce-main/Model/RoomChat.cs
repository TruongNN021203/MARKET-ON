using System;
using System.Collections.Generic;

#nullable disable

namespace Ecommerce_Project.Model
{
    public partial class RoomChat
    {
        public RoomChat()
        {
            Messages = new HashSet<Message>();
        }

        public string IdRoom { get; set; }
        public string RoomName { get; set; }
        public string IdAcc { get; set; }

        public virtual Account IdAccNavigation { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
    }
}
