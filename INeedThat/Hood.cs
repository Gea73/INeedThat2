using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class Hood
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }

        public virtual List<Crew> CrewInHood { get; set; } = new();

        // Foreign Keys (nullable for optional navigation)
        public int? AdjTopId { get; set; }
        public int? AdjBotId { get; set; }
        public int? AdjRigId { get; set; }
        public int? AdjLefId { get; set; }

        // Navigation Properties
        public virtual Hood? AdjTop { get; set; }
        public virtual Hood? AdjBot { get; set; }
        public virtual Hood? AdjRig { get; set; }
        public virtual Hood? AdjLef { get; set; }


        public Hood(string name,int value)
        {
            Name = name;
            Value = value;
        }

        public override string ToString()
        {
            return $"{Name} ${Value} " +
                   $"TOP:{AdjTop?.Name ?? "None"} " +
                   $"BOT:{AdjBot?.Name ?? "None"} " +
                   $"RIG:{AdjRig?.Name ?? "None"} " +
                   $"LEF:{AdjLef?.Name ?? "None"}";
        }
    }
}
