using System;
using System.Collections.Generic;

namespace WEB_SHOW_LED.Models.Entities
{
    public partial class ListLed
    {
        public int IdLed { get; set; }
        public int IdRoom { get; set; }
        public string? NameLed { get; set; }
        public double MinTemp { get; set; }
        public double MaxTemp { get; set; }
        public double MinHumi { get; set; }
        public double MaxHumi { get; set; }
        public string? Note { get; set; }
        public bool? Change { get; set; }
        public string? Addsread { get; set; }
        public string? Adds { get; set; }
        public int? Plc { get; set; }
        public double? OffsetTemp { get; set; }
        public double? OffsetHumi { get; set; }
        public double? DeltaH { get; set; }
        public double? DeltaT { get; set; }
        public double? Timeoff { get; set; }
        public double Enstatus { get; set; }
    }
}
