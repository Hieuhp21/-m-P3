using System;
using System.Collections.Generic;

namespace WEB_SHOW_LED.Models.Entities
{
    public partial class BkListRoom
    {
        public int IdRoom { get; set; }
        public string? NameRoom { get; set; }
        public string? ListUser { get; set; }
        public int? Floor { get; set; }
        public string? Note { get; set; }
    }
}
