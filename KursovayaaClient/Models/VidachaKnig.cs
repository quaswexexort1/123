using System;
using System.Collections.Generic;

namespace KursovayaaClient.Models
{

    public partial class VidachaKnig
    {
        public int Id { get; set; }
        public string Nazvanie { get; set; }
        public int ChitatelId { get; set; }

        public DateTime? DataVidachi { get; set; }
        public DateTime? DataVozvrata { get; set; }

        public int IdKniga { get; set; }

    }
}