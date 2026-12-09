using System;
using System.Collections.Generic;

namespace MomentumCRM.Models
{
    public class SyncStatusDto
    {
        public bool Configured { get; set; }
        public bool Online { get; set; }
        public bool Running { get; set; }
        public bool Success { get; set; }
        public DateTime? LastRunUtc { get; set; }
        public int Pushed { get; set; }
        public int Pulled { get; set; }
        public int Deleted { get; set; }
        public int Pending { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
    }
}