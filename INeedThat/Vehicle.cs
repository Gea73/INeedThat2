using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Seats { get; set; }
        public int Armor { get; set; }
        public int OwnerId { get; set; }
        public virtual Player Owner { get; set; }

        // One-to-Many: A Vehicle can have many passengers (Crew members)
        public virtual List<Crew> Passengers { get; set; } = new List<Crew>();

        // Constructor for EF Core
        public Vehicle() { }

        public Vehicle(string name, int seats, int armor,Player owner)
        {
            Name = name;
            Seats = seats;
            Armor = armor;
            Owner = owner;
        }

        public override string ToString()
        {
            int passangers = Passengers.Count;


            return $"{Name} SEA:{Seats} ARM:{Armor} PAS:{passangers}\n";
        }


    }
}
