using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class Gun
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Firepower { get; set; }
        public int OwnerId { get; set; }
        public virtual Player Owner { get; set; }
      
        public virtual Crew? UsedBy { get; set; }

        // Constructor for EF Core
        public Gun() { }

        public Gun(string name, int firepower, Player owner)
        {
            Name = name;
            Firepower = firepower;
            Owner = owner;
        }

        public override string ToString()
        {
            string usedBy = "Nobody";

            if (UsedBy != null)
            {
                usedBy = UsedBy.Name;
            }

            return $"{Name} FIR:{Firepower} USED:{usedBy}\n";
        }

    }
}
