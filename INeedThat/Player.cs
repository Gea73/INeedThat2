using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class Player
    {
        public int Id { get; set; }
        public bool Human { get;  set; }
        public string Name { get;  set; }
        public int Cash { get; set; }
        public int Respect { get; set; }

        // --- Navigation Properties for Relationships ---

        // One-to-Many: A Player has many Crew members.
        public virtual List<Crew> PlayerCrew { get; set; } = new List<Crew>();

        // One-to-Many: A Player has many Guns in their stock.
        public virtual List<Gun> GunStock { get; set; } = new List<Gun>();

        // One-to-Many: A Player has many Vehicles.
        public virtual List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

        // Constructor for EF Core
        public Player() { }

        public Player(string name, bool human)
        {
            Name = name;
            Human = human;
            Respect = 5;
            Cash = 100000;
        }

        public override string ToString()
        {
            string playerCrew = string.Join(", ", PlayerCrew.Select(c => c.Name));
            string gunStock = string.Join(", ", GunStock.Select(g => g.Name));

            return $"Name:{Name} Cash:{Cash} Respect:{Respect} CrewMembers:{playerCrew} GunStock:{gunStock}";

        }


    }
}

