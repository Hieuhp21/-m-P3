using System;
using System.Collections.Generic;

namespace WEB_SHOW_LED.Models.Entities
{
    public partial class DataNow
    {
        public int? IdLed { get; set; }
        public DateTime Time0 { get; set; }
        public double Temp { get; set; }
        public double Humi { get; set; }
        public int Alarm { get; set; }
    }
}
