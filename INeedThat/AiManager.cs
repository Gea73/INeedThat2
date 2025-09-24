using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class AiManager
    {

        Random random = new Random();
        public void EnemyAiPlacement(Game game)
        {
            List<Player> enemyAis = game.PlayersInGame.Where(p => p.Human == false).ToList();

            if (enemyAis.Count < 1) return;

            List<int> ocuppiedHoodsIds = game.GameMap.MapHoods.Where(h => h.CrewInHood.Count > 0).Select(h => h.Id).ToList();

            List<Hood> availableHoods = game.GameMap.MapHoods.Where(h => !ocuppiedHoodsIds.Contains(h.Id)).OrderBy(h => random.Next()).ToList();

            if (availableHoods.Count < enemyAis.Count)
            {
                Console.WriteLine("CRITICAL ERROR: Not enough available hoods to place all enemy AI.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < enemyAis.Count; i++)
            {
                Player enemy = enemyAis[i];
                Hood chosenHood = availableHoods[i]; // Get the next available shuffled hood

                Crew captain = enemy.PlayerCrew.FirstOrDefault(c => c.Captain == true);
                if (captain != null)
                {
                    captain.Location = chosenHood;
                    chosenHood.CrewInHood.Add(captain);
                    Console.WriteLine($"{enemy.Name} started on {chosenHood.Name} with captain {captain.Name}");
                }




            }
            Console.ReadKey();
        }

        public void EnemyAiTurn(Game game, CrewManagement crewManagement)
        {
            List<Player> enemyAis = game.PlayersInGame.Where(p => p.Human == false).ToList();
            foreach (Player player in enemyAis)
            {

                if (!player.PlayerCrew.Any(c => c.Captain == true))
                {
                    Console.WriteLine($"Captain of {player.Name} is gone");

                    Crew newCaptain = player.PlayerCrew.OrderByDescending(c => c.Loyalty).FirstOrDefault();
                    if (newCaptain != null)
                    {
                        newCaptain.Captain = true;
                        Console.WriteLine($"{newCaptain.Name} is the new captain of {newCaptain.Aff.Name}");
                        player.PlayerCrew.ForEach(c => c.DecreaseLoyalty(1));
                    }
                    else
                    {
                        Console.WriteLine("Nobody left to be captain");
                        return;
                    }
                }

                if (player.Respect <= 3 && player.Cash >= 3000)
                {
                    crewManagement.RecruitCrewAi(game, player);

                }
                else if (player.Respect <= 5)
                {
                    crewManagement.RecruitCrewAi(game, player);
                    crewManagement.RecruitCrewAi(game, player);

                }
                else
                {
                    crewManagement.RecruitCrewAi(game, player);
                    crewManagement.RecruitCrewAi(game, player);
                    crewManagement.RecruitCrewAi(game, player);
                }

                Dictionary<string, int> decisions = new Dictionary<string, int>
                {
                {"Attack",0},
                {"Fortify",0},
                {"Expand",0},
                {"Buy",0},
                };

                var dominatedHoods = player.PlayerCrew
                    .Where(c => c.Location != null)
                    .Select(c => c.Location)
                    .Distinct()
                    .ToList();

                var adjacentHoods = dominatedHoods.SelectMany(h => new[] { h.AdjTop, h.AdjBot, h.AdjLef, h.AdjRig })
                    .Where(h => h != null)
                    .Distinct().ToList();

                var allOccupiedIds = game.PlayersInGame
                 .SelectMany(p => p.PlayerCrew)
                 .Where(c => c.Location != null)
                 .Select(c => c.Location.Id);

                var adjacentFreeHoods = adjacentHoods
                    .Where(h => !allOccupiedIds.Contains(h.Id))
                    .ToList();

                var adjacentEnemyHoods = adjacentHoods
                  .Where(h => allOccupiedIds.Contains(h.Id) && !dominatedHoods.Select(mh => mh.Id).Contains(h.Id))
                  .ToList();

                int crewCount = player.PlayerCrew.Count;
                #region Expand
                if (crewCount >= 3)
                {
                    if (dominatedHoods.Count > 0 && adjacentFreeHoods.Count > 0 && (crewCount / dominatedHoods.Count) > 3)
                    {
                        decisions["Expand"] += 50;
                        if (crewCount / dominatedHoods.Count > 5)
                        {
                            decisions["Expand"] += 50;
                        }
                    }
                    if (adjacentFreeHoods.Count >= 3)
                    {
                        decisions["Expand"] += 50;
                    }
                }
                #endregion

                #region Attack & Fortify
                int powerAdjacentHoods = adjacentEnemyHoods.Sum(h => h.CrewInHood.Sum(c => c.Brutality + c.GunEquip?.Firepower ?? 0));
                int powerDominatedHoods = dominatedHoods.Sum(ho => ho.CrewInHood.Sum(c => c.Brutality + c.GunEquip?.Firepower ?? 0));
                if (powerAdjacentHoods < powerDominatedHoods)
                {
                    decisions["Attack"] += 50;
                    if (powerDominatedHoods - powerAdjacentHoods > 10)
                    {
                        decisions["Attack"] += 50;
                    }
                    if (powerDominatedHoods - powerAdjacentHoods > 20)
                    {
                        decisions["Attack"] += 50;
                    }

                }
                else
                {
                    decisions["Fortify"] += 50;
                    if (powerAdjacentHoods - powerDominatedHoods > 10)
                    {
                        decisions["Fortify"] += 50;
                    }
                    if (powerAdjacentHoods - powerDominatedHoods > 20)
                    {
                        decisions["Fortify"] += 50;
                    }
                    if (crewCount < 3)
                    {
                        decisions["Fortify"] += 50;
                    }
                }
                #endregion

                #region Buy Modifiers
                if (player.Cash >= 10000)
                {
                    int cash10 = player.Cash / 10000;
                    for (int i = 0; i < cash10; i++)
                    {
                        decisions["Buy"] += 50;
                    }

                }

                #endregion

                List<KeyValuePair<string, int>> finalDecisions = decisions.OrderByDescending(kvp => kvp.Value).Take(2).ToList();

                for (int i = 0; i < 2; i++)
                {
                    var finalDecision = finalDecisions[i];
                    // Add a fallback for a zero-score tie
                    if (finalDecisions[i].Value == 0)
                    {
                        // If all scores are 0, default to Fortify or another safe action
                        finalDecision = decisions.FirstOrDefault(d => d.Key == "Fortify");
                    }

                    switch (finalDecision.Key)
                    {
                        case "Expand":
                            // TODO: Add logic for the AI to move crew to an adjacentFreeHood
                            break;
                        case "Attack":
                            // TODO: Add logic for the AI to initiate combat in an adjacentEnemyHood
                            break;
                        case "Fortify":
                            // TODO: Add logic for the AI to rearrange troops for better defense
                            break;
                        case "Buy":
                            // TODO: Add logic for the AI to buy guns or other items
                            var gunMarket = new Dictionary<int, (string name, int power, int unitCost)>
    {
        { 1, ("Knife", 1, 50) },
        { 2, ("Revolver .22", 5, 500) },
        { 3, ("Revolver .38", 7, 1000) },
        { 4, ("Taurus G2 9mm", 9, 1500) },
        { 5, ("G19", 11, 2000) },
        { 6, ("Shotgun 12", 14, 3000) },
        { 7, ("Glock Rajada", 15, 3500) },
        { 8, ("MP5", 16, 7000) },
        { 9, ("Rifle T4 5.56mm", 18, 10000) },
        { 10, ("FAL 7.62", 20, 15000) },
        { 11, ("AK-47", 21, 20000) },
       { 12, ("Barrett .50", 30, 50000) },
    };
                            bool boughtGuns = false;
                            while (boughtGuns == false)
                            {
                                Random rand = new Random();
                                int dice = rand.Next(1, 12 + 1);
                                int quantity = rand.Next(1, 20 + 1);

                                if (!gunMarket.TryGetValue(dice, out var gunData))
                                {
                                    Console.WriteLine("Error: Invalid dice roll");
                                    return;
                                }

                                if (dice == 12)
                                {
                                    quantity = 1;
                                }
                                string gunName = gunData.name;
                                int gunPower = gunData.power;
                                int unitCost = gunData.unitCost;
                                int totalCost = quantity * unitCost;

                                if (player.Cash >= totalCost)
                                {
                                    player.Cash -= totalCost;

                                    for (int j = 1; j <= quantity; j++)
                                    {
                                        player.GunStock.Add(new Gun(gunName, gunPower, player));
                                    }
                                    boughtGuns = true;
                                }
                            }

                            List<Gun> allAvailableGuns = new List<Gun>(player.GunStock);
                            allAvailableGuns.AddRange(player.PlayerCrew
                                                            .Where(c => c.GunEquip != null)
                                                            .Select(c => c.GunEquip));
                            player.GunStock.Clear();
                            foreach (Crew crew in player.PlayerCrew)
                            {
                                crew.GunEquip = null;
                            }
                            List<Gun> sortedGuns = allAvailableGuns.OrderByDescending(g => g.Firepower).ToList();

                            int gunsToDistribute = Math.Min(player.PlayerCrew.Count, sortedGuns.Count);
                            for (int k = 0; k < gunsToDistribute; k++)
                            {
                                player.PlayerCrew[k].GunEquip = sortedGuns[k];
                            }
                            if (sortedGuns.Count > gunsToDistribute)
                            {
                                List<Gun> leftoverGuns = sortedGuns.Skip(gunsToDistribute).ToList();

                                player.GunStock.AddRange(leftoverGuns);
                            }
                            break;
                            /*
                                                        int allCrewCheckTwice = player.PlayerCrew.Count * 2;
                                                        while (player.GunStock.Count > 0 || )
                                                        {
                                                            foreach (Crew crew in player.PlayerCrew)
                                                            {
                                                                if (player.GunStock.Count == 0)
                                                                {
                                                                    break;
                                                                }
                                                                Gun bestGun = player.GunStock.OrderByDescending(g => g.Firepower).FirstOrDefault();

                                                                if (crew.GunEquip == null)
                                                                {
                                                                    crew.GunEquip = bestGun;
                                                                    player.GunStock.Remove(bestGun);
                                                                }
                                                                else if (crew.GunEquip.Firepower < bestGun.Firepower)
                                                                {
                                                                    Gun actualGun = crew.GunEquip;
                                                                    crew.GunEquip = bestGun;
                                                                    player.GunStock.Add(actualGun);
                                                                    player.GunStock.Remove(bestGun);
                                                                }

                                                            }
                                                        }

                            
                          
                    }

                }
            }
        }

        */
                    }
                }
            }
        }
    }
}