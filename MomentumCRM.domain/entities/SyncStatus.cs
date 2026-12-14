using System;
using System.Collections.Generic;

namespace MomentumCRM.domain.entities
{
    // Where the local-to-cloud sync stands. It is worked out while the app runs, so it is not a table (it is not in any DbContext).
    public class SyncStatus
    {
        public bool Configured { get; set; }          // the cloud connection strings are in the settings

        public bool Online { get; set; }              // the cloud was reachable at the last attempt

        public bool Running { get; set; }

        public bool Success { get; set; }             // the last run finished without errors

        public DateTime? LastRunUtc { get; set; }

        public int Pushed { get; set; }               // rows sent to the cloud in the last run

        public int Pulled { get; set; }               // rows received from the cloud

        public int Deleted { get; set; }

        public int Pending { get; set; }              // local changes not sent yet

        public string Message { get; set; } = string.Empty;

        public List<string> Errors { get; set; } = new List<string>();
    }
}