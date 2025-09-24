using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public enum CrewStatus { Active, InHospital, InPrison }

    public class Crew
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Brutality { get; set; }
        public int Hustle { get; set; }
        public int Snoop { get; set; }
        public int Loyalty { get; set; }
        public int Heat { get; set; }
        public bool Lieutenant { get; set; }
        public bool Captain { get; set; }
        public CrewStatus Status { get; set; } = CrewStatus.Active;
        public int MonthsUnavailable { get; set; }
        public bool AlreadyMovedThisTurn { get; set; }
        public int PlayerAffId { get; set; }
        public virtual Player Aff { get; set; }
        public int? HoodLocationId { get; set; }
        public virtual Hood? Location { get; set; }
        public int? GunEquipId { get; set; }
        public virtual Gun GunEquip { get; set; }
        public int? VehicleId { get; set; }
        public virtual Vehicle Vehicle { get; set; }


        public Crew() { }

        public Crew(string name, Player aff, int brutality, int hustle, int snoop, int loyalty)
        {
            Name = name;
            Aff = aff;
            Brutality = brutality;
            Hustle = hustle;
            Snoop = snoop;
            Loyalty = loyalty;
        }

        public override string ToString()
        {
            string location = "Unassigned";
            string gun = "Unarmed";
            string rank = "";
            //Determining generic strings if the crew its unassigned
            if (Location != null)
            {
                location = Location.Name;
            }
            if (GunEquip != null)
            {
                gun = GunEquip.Name;
            }

            //string if its a captain
            if (Captain == true)
            {
                rank = "Captain:";

            }
            //string if its a lieutenant
            else if (Lieutenant == true)
            {
                rank = "Lieutenant:";

            }
            //string if its a soldier


            return $"{rank}{Name} Aff:{Aff.Name} Gun:{gun} BRU:{Brutality} HUS:{Hustle} SNO:{Snoop} LOY:{Loyalty} LOC:{location} HEAT:{Heat}";

        }
        public void DecreaseLoyalty(int decrease)
        {          
                this.Loyalty -= decrease;              
        }
        public void DecreaseHeat(int decrease)
        {
           
                this.Heat -= decrease;
             
        }
        public void IncreaseLoyalty(int increase)
        {
            
               this.Loyalty += increase;
           
        }
        public void IncreaseHeat(int increase)
        {
           
                this.Heat += increase;
                
        }
        public void SetHeat(int value)
        {
           
               this. Heat = value;
              
        }
    }
}
