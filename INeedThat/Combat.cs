using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{

    public class Combat
    {
        private const int GRAZING_SHOT = 2;
        private const int MINOR_WOUND = 3;
        private const int SERIOUS_WOUND = 4;
        private static readonly Random _random = new Random();
        private readonly GameDbContext _db;

        public Combat(GameDbContext db)
        {
            _db = db;
        }
        public async Task StartCombat(Game game, Hood hoodDisputed, Player attacker)
        {
            
            _db.Update(hoodDisputed);
            List<Player> playersInHood = hoodDisputed.CrewInHood.Select(c => c.Aff).Distinct().ToList();


            if (!playersInHood.Any())
            {
                Console.WriteLine($"The {attacker.Name} take the hood without a fight!");
                Console.ReadKey();
                return;
            }

            Player defender = playersInHood
                  .OrderByDescending(p => p.PlayerCrew
                      .Where(c => c.Location?.Id == hoodDisputed.Id && c.Aff.Id != attacker.Id)
                      .Sum(c => c.Brutality + (c.GunEquip?.Firepower ?? 0))) // Safely handle null guns
                  .FirstOrDefault();

            if (defender == null)
            {
                Console.WriteLine("No opponent found in this hood.");
                Console.ReadKey();
                return;
            }

            List<Crew> attackerCrewInHood = attacker.PlayerCrew.Where(c => c.Location?.Id == hoodDisputed.Id).ToList();
            List<Crew> defenderCrewInHood = defender.PlayerCrew.Where(c => c.Location?.Id == hoodDisputed.Id).ToList();

            if (!attackerCrewInHood.Any() || !defenderCrewInHood.Any())
            {
                Console.WriteLine("One of the sides has no crew in the hood to fight. Combat cancelled.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine($"COMBAT START:{attacker.Name} vs {defender.Name} in {hoodDisputed.Name}");
            Console.WriteLine($"{attacker.Name} forces:{attackerCrewInHood.Count} | {defender.Name} forces:{defenderCrewInHood.Count}\n");

            List<Crew> smallerSide = attackerCrewInHood.Count <= defenderCrewInHood.Count ? attackerCrewInHood : defenderCrewInHood;
            List<Crew> largerSide = attackerCrewInHood.Count > defenderCrewInHood.Count ? attackerCrewInHood : defenderCrewInHood;

            int baseOpponents = largerSide.Count / smallerSide.Count;
            int extraOpponents = largerSide.Count % smallerSide.Count;
            int largerSideIndex = 0;
            for (int i = smallerSide.Count - 1; i >= 0; i--)
            {
                if (largerSideIndex >= largerSide.Count) break;

                Crew crew = smallerSide[i];

                int opponentsQuantity = baseOpponents;
                if (extraOpponents > 0)
                {
                    opponentsQuantity++;
                    extraOpponents--;
                }

                List<Crew> opponents = new List<Crew>();

                for (int j = 0; j < opponentsQuantity && largerSideIndex < largerSide.Count; j++)
                {
                    opponents.Add(largerSide[largerSideIndex]);
                    largerSideIndex++;
                }


                if (!opponents.Any()) continue;


                int powerSide1 = crew.Brutality + (crew.GunEquip?.Firepower ?? 0) + _random.Next(0, 3);
                int powerSide2 = opponents.Sum(c => c.Brutality + (c.GunEquip?.Firepower ?? 0)) + _random.Next(0, 3);
                 crew.IncreaseHeat(1);
                opponents.ForEach( c => c.IncreaseHeat(1));

                Console.WriteLine($" {crew.Name} with a {crew.GunEquip?.Name ?? "Unarmed"} with power:{powerSide1} fighting against |");
                opponents.ForEach(opponent => Console.WriteLine($" {opponent.Name} with a {opponent.GunEquip?.Name ?? "Unarmed "} with power:{powerSide2}"));


                int PowerDiference = Math.Abs(powerSide1 - powerSide2);


                if (PowerDiference == 0)
                {
                    Console.WriteLine("They exchange shoots but missed ");
                }
                else if (PowerDiference < GRAZING_SHOT)
                {
                    Console.WriteLine("He got hitted with a grazing shot ");
                    if (powerSide1 > powerSide2)
                    {
                        foreach (Crew opponent in opponents)
                        {
                            opponent.MonthsUnavailable += 1;
                        }
                    }
                    else
                    {
                        crew.MonthsUnavailable += 1;
                    }
                }
                else if (PowerDiference < MINOR_WOUND)
                {
                    Console.WriteLine("He got hitted in the foot ");
                    if (powerSide1 > powerSide2)
                    {
                        foreach (Crew opponent in opponents)
                        {
                            opponent.MonthsUnavailable += 2;
                        }
                    }
                    else
                    {
                        crew.MonthsUnavailable += 2;
                    }
                }
                else if (PowerDiference < SERIOUS_WOUND)
                {
                    Console.WriteLine("He got hitted in the arm ");
                    if (powerSide1 > powerSide2)
                    {
                        opponents.ForEach(op => op.MonthsUnavailable += 3);

                    }
                    else
                    {
                        crew.MonthsUnavailable += 3;
                    }
                }
                else
                {
                    Console.WriteLine("He got shotted multiple times");
                    if (powerSide1 > powerSide2)
                    {
                        opponents.ForEach(op => Console.WriteLine($" {op.Name} is gone."));
                        foreach (Crew deadOpponent in opponents)
                        {
                            // Find owner and remove from the main game state
                            Player owner = game.PlayersInGame.FirstOrDefault(p => p.Id == deadOpponent.Aff.Id);

                            _db.CrewMembers.Remove(deadOpponent);
                          
                            largerSide.Remove(deadOpponent);
                            
                        }

                    }
                    else
                    {

                        Console.WriteLine($"{crew.Name} is gone.");
                        Player owner = game.PlayersInGame.FirstOrDefault(p => p.Id == crew.Aff.Id);
                        _db.CrewMembers.Remove(crew);
                        smallerSide.Remove(crew);
                       

                    }

                }
                Console.ReadKey();
            }

            var remainingAttackers = attacker.PlayerCrew.Count(c => c.Location?.Id == hoodDisputed.Id);
            var remainingDefenders = defender.PlayerCrew.Count(c => c.Location?.Id == hoodDisputed.Id);

            if (remainingAttackers > 0 && remainingDefenders == 0)
            {
                Console.WriteLine($"The {attacker.Name} have won the battle and taken the hood!");
            }
            else if (remainingDefenders > 0 && remainingAttackers == 0)
            {
                Console.WriteLine($"The {defender.Name} have successfully defended their turf!");
            }
            else
            {
                Console.WriteLine("The battle ends in a bloody statemale.");
            }
            await _db.SaveChangesAsync();
            Console.ReadKey();
        

        }

    }

}




