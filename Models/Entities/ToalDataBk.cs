using System;
using System.Collections.Generic;

namespace WEB_SHOW_LED.Models.Entities
{
    public partial class ToalDataBk
    {
        public int IdLog { get; set; }
        public int IdLed { get; set; }
        public DateTime Time0 { get; set; }
        public double Temp { get; set; }
        public double Humi { get; set; }
        public double MinTemp { get; set; }
        public double MaxTemp { get; set; }
        public double MinHumi { get; set; }
        public double MaxHumi { get; set; }
        public string? Alarm { get; set; }
        public string? Note { get; set; }
        public double? OldTemp { get; set; }
        public double? OldHumi { get; set; }
    }
}
