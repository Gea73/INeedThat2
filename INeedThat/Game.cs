using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class Game:IDisposable
    {
        public List<Player> PlayersInGame { get; private set; }
        public Map GameMap { get; private set; }
        public int Turn { get; private set; }
        bool _disposed = false;

        private readonly GameDbContext _db;

        private static readonly Random _random = new Random();
        //method to create the players

        public Game()
        {
            PlayersInGame = new List<Player>();
            GameMap = new Map();
            Turn = 0;
            _db = new GameDbContext();
            
        }

        public async Task CreatePlayers(Game game)
        {

            int numPlayers = Input.ReadInt("How many players do you want in the game?(Max:5)");
            //guaranteeing correct input
            while (numPlayers < 2 || numPlayers > 5)
            {
                Console.WriteLine("Minimal number of player is 2 Max is 5");
                numPlayers = Input.ReadInt("How many players do you want in the game?(Max:5)");
            }
            //for to create the numbers of players wanted
            bool humanPlayerCreated = false;
            for (int i = 1; i < numPlayers; i++)
            {

                if (!humanPlayerCreated)
                {
                    Console.WriteLine("Player is human?");
                    int choice = Input.YesorNoInput();
                    if (choice == 1)
                    {
                        Player player = await PlayerCreation(true);
                        PlayersInGame.Add(player);

                        humanPlayerCreated = true;
                    }
                    //guarante correct input
                    else
                    {
                        Player player = await PlayerCreation(false);
                        PlayersInGame.Add(player);
                    }
                }

                //if the player is human he will be playable         
                //npc ai creating
            }
            if (!humanPlayerCreated)
            {
                Console.WriteLine("\nA human player is required to start. Creating a human player.");
                Player player = await PlayerCreation(true);
                PlayersInGame.Add(player);
            }
            else
            {
                Player player = await PlayerCreation(false);
                PlayersInGame.Add(player);
            }
        }
        public async Task<Player> PlayerCreation(bool isHuman)
        {
            

            string playerName = Input.ReadString("\nFaction Name:");
            Player player = new Player(playerName, isHuman);

            string captainName = Input.ReadString("Captain Name:");
            Gun captainGun = new Gun("Colt 1911", 5, player);
            Crew captain = new Crew(captainName, player, 10, 10, 10, 10);

            captain.GunEquip = captainGun;
            captain.Captain = true;
            player.PlayerCrew.Add(captain);
            _db.Players.Add(player);

            await _db.SaveChangesAsync();



            Console.WriteLine(player);
            Console.WriteLine(captain);

            return player;
        }
        public async Task CreateMap(Game game)
        {
            Map map = new Map();

            int choice = Input.ReadInt("1:Caxias do Sul 2:New York 3:Chicago");
            //guarante correct input
            while (choice < 1 || choice > 3)
            {
                Console.WriteLine("Invalid city");
                choice = Input.ReadInt("1:Caxias do Sul 2:New York 3:Chicago");
            }

            

            while (map.MapHoods.Count == 0)
            {
                switch (choice)
                {
                    case 1:
                        {
                           
                            if (!_db.Hoods.Any())
                            {
                                Hood priMa = new Hood("1ºMaio", 4);
                                Hood priJa = new Hood("1ºMaio Jd America", 3);
                                Hood Burg = new Hood("Burgo", 3);
                                Hood Anten = new Hood("Antena", 4);
                                Hood Burac = new Hood("Buraco", 3);
                                Hood Fatim = new Hood("Fatima Baixo", 3);
                                Hood Pione = new Hood("Pioneiro", 2);
                                Hood Cent = new Hood("Centenario", 2);
                                Hood Cinq = new Hood("Cinquentenário", 4);
                                Hood Reol = new Hood("Reolon", 3);
                                Hood Cruze = new Hood("Cruzeiro", 2);
                                Hood Pedr = new Hood("Pedreira", 2);
                                Hood Pla = new Hood("Planalto", 3);
                                Hood Vict = new Hood("São Victor", 2);
                                Hood Chap = new Hood("Chapa", 3);
                                Hood Charq = new Hood("Charqueadas", 1);
                                Hood Mont = new Hood("Monte Carmelo", 2);
                                Hood Diam = new Hood("Diamantino", 3);
                                Hood Roci = new Hood("Rocinha", 3);
                                Hood Pres = new Hood("Presidente Vargas", 1);
                                Hood Camp = new Hood("Campos da Serra", 2);
                                Hood StFe = new Hood("Santa Fé", 4);
                                Hood Cany = new Hood("Canyon", 3);
                                Hood Bel = new Hood("Belo Horizonte", 2);
                                Hood Ipe = new Hood("Vila Ipê", 3);
                                Hood Ser = new Hood("Serrano", 2);
                                Hood Ira = new Hood("Jardim Iracema", 1);
                                Hood Fil = new Hood("Filomena", 2);
                                Hood Cast = new Hood("Castelo", 2);
                                Hood Sec = new Hood("Seculo XX", 2);
                                Hood Des = new Hood("Desvio Rizzo", 1);
                                Hood Urb = new Hood("Região Urbana", 0);

                                map.MapHoods.Add(priMa); map.MapHoods.Add(priJa);
                                map.MapHoods.Add(Burg); map.MapHoods.Add(Anten); map.MapHoods.Add(Burac);
                                map.MapHoods.Add(Fatim); map.MapHoods.Add(Pione); map.MapHoods.Add(Cent);
                                map.MapHoods.Add(Cany); map.MapHoods.Add(StFe); map.MapHoods.Add(Ipe); map.MapHoods.Add(Bel);
                                map.MapHoods.Add(Ser); map.MapHoods.Add(Ira); map.MapHoods.Add(Fil); map.MapHoods.Add(Cast);
                                map.MapHoods.Add(Diam); map.MapHoods.Add(Camp); map.MapHoods.Add(Roci); map.MapHoods.Add(Pres);
                                map.MapHoods.Add(Pla); map.MapHoods.Add(Vict); map.MapHoods.Add(Chap);
                                map.MapHoods.Add(Mont); map.MapHoods.Add(Des); map.MapHoods.Add(Charq); map.MapHoods.Add(Reol);
                                map.MapHoods.Add(Cinq); map.MapHoods.Add(Sec); map.MapHoods.Add(Cruze); map.MapHoods.Add(Pedr);

                                _db.Hoods.AddRange(map.MapHoods);


                                await _db.SaveChangesAsync();
                                //define the adjacences of each hood
                                //prima prija
                                priMa.AdjTop = Fatim; priJa.AdjTop = Fatim;
                                priMa.AdjBot = Urb; priJa.AdjBot = Urb;
                                priMa.AdjRig = priJa; priJa.AdjRig = Burg;
                                priMa.AdjLef = Urb; priJa.AdjLef = priMa;
                                //burg anten burac
                                Burg.AdjTop = priJa; Anten.AdjTop = Burg; Burac.AdjTop = Anten;
                                Burg.AdjBot = Anten; Anten.AdjBot = Burac; Burac.AdjBot = Urb;
                                Burg.AdjRig = Pres; Anten.AdjRig = Burg; Burac.AdjRig = Anten;
                                Burg.AdjLef = priJa; Anten.AdjLef = Burg; Burac.AdjLef = Anten;
                                //fatim pione cent
                                Fatim.AdjTop = Cent; Pione.AdjTop = Cent; Cent.AdjTop = StFe;
                                Fatim.AdjBot = priMa; Pione.AdjBot = Urb; Cent.AdjBot = Fatim;
                                Fatim.AdjRig = Sec; Pione.AdjRig = Fatim; Cent.AdjRig = Sec;
                                Fatim.AdjLef = Pione; Pione.AdjLef = Urb; Cent.AdjLef = Pione;
                                //stfe cany ipe bel
                                StFe.AdjTop = Cany; Cany.AdjTop = Urb; Ipe.AdjTop = Cany; Bel.AdjTop = Cany;
                                StFe.AdjBot = Cent; Cany.AdjBot = StFe; Ipe.AdjBot = Cent; Bel.AdjBot = Cent;
                                StFe.AdjRig = Bel; Cany.AdjRig = Ser; Ipe.AdjRig = StFe; Bel.AdjRig = Ser;
                                StFe.AdjLef = Ipe; Cany.AdjLef = Ipe; Ipe.AdjLef = Urb; Bel.AdjLef = StFe;
                                // ser ira fil cast sec
                                Ser.AdjTop = Ira; Ira.AdjTop = Urb; Fil.AdjTop = Urb; Cast.AdjTop = Ser; Sec.AdjTop = Ser;
                                Ser.AdjBot = Sec; Ira.AdjBot = Ser; Fil.AdjBot = Ser; Cast.AdjBot = Diam; Sec.AdjBot = Urb;
                                Ser.AdjRig = Cast; Ira.AdjRig = Urb; Fil.AdjRig = Ira; Cast.AdjRig = Urb; Sec.AdjRig = Cast;
                                Ser.AdjLef = Fil; Ira.AdjLef = Fil; Fil.AdjLef = Urb; Cast.AdjLef = Sec; Sec.AdjLef = Fatim;
                                // diam cap roci pres
                                Diam.AdjTop = Cast; Camp.AdjTop = Cast; Roci.AdjTop = Diam; Pres.AdjTop = Diam;
                                Diam.AdjBot = Roci; Camp.AdjBot = Roci; Roci.AdjBot = Cruze; Pres.AdjBot = Cruze;
                                Diam.AdjRig = Camp; Camp.AdjRig = Urb; Roci.AdjRig = Camp; Pres.AdjRig = Roci;
                                Diam.AdjLef = Pres; Camp.AdjLef = Diam; Roci.AdjLef = Pres; Pres.AdjLef = Burg;
                                // plan vict chap
                                Pla.AdjTop = Urb; Vict.AdjTop = Pla; Chap.AdjTop = Pla;
                                Pla.AdjBot = Vict; Vict.AdjBot = Mont; Chap.AdjBot = Vict;
                                Pla.AdjRig = Cruze; Vict.AdjRig = Urb; Chap.AdjRig = Pla;
                                Pla.AdjLef = Chap; Vict.AdjLef = Chap; Chap.AdjLef = Urb;
                                // mont des charq reol
                                Mont.AdjTop = Vict; Des.AdjTop = Charq; Charq.AdjTop = Cinq; Reol.AdjTop = Urb;
                                Mont.AdjBot = Urb; Des.AdjBot = Urb; Charq.AdjBot = Des; Reol.AdjBot = Des;
                                Mont.AdjRig = Vict; Des.AdjRig = Mont; Charq.AdjRig = Urb; Reol.AdjRig = Cinq;
                                Mont.AdjLef = Des; Des.AdjLef = Reol; Charq.AdjLef = Des; Reol.AdjLef = Urb;
                                // cinq cruze pedr
                                Cinq.AdjTop = Urb; Cruze.AdjTop = Roci; Pedr.AdjTop = Urb;
                                Cinq.AdjBot = Charq; Cruze.AdjBot = Pla; Pedr.AdjBot = Urb;
                                Cinq.AdjLef = Reol; Cruze.AdjRig = Pedr; Pedr.AdjRig = Urb;
                                Cinq.AdjRig = Urb; Cruze.AdjLef = Pres; Pedr.AdjLef = Cruze;
                                //add hoods to the the list of hoods in the game map
                                await _db.SaveChangesAsync();

                            }

                            else
                            {
                                Console.WriteLine("City already in database");
                                map.MapHoods = _db.Hoods.ToList();
                            }
                            break;
                        }
                    case 2:
                        Console.WriteLine("Not avaliable");
                        Console.ReadLine();
                        choice = 1;
                        break;
                    case 3:
                        Console.WriteLine("Not avaliable");
                        Console.ReadLine();
                        choice = 1;
                        break;
                    default:
                        Console.WriteLine("Wrong Input");
                        Console.ReadLine();
                        break;

                }
                //define the map created as the gamemap
                GameMap = map;
                Console.WriteLine(GameMap);
            }
        }
        public async Task Menu(Game game)
        {
            Console.WriteLine("Game Started Welcome Homie");
            Console.ReadLine();
            Console.Clear();
            //define if the game will keep looping menu
            bool gameRunning = true;
            Player humanPlayer = PlayersInGame.FirstOrDefault(p => p.Human);
            if (humanPlayer == null)
            {
                Console.WriteLine("Human player null");
                return;
            }
            
            Market market = new Market(_db);
             CrewManagement crewManager = new CrewManagement(_db);
            AiManager aiManager = new AiManager();
            //look for a human player to define as a real player
         
            //testing rival
            // aiManager.EnemyAiPlacement(game);

            while (gameRunning)
            {
                if (humanPlayer.PlayerCrew.Count < 1)
                {
                    Console.WriteLine("Your gang is disbanded you lost everyone");
                    Console.ReadLine();
                    gameRunning = false;
                    break;
                }
                if (!humanPlayer.PlayerCrew.Any(c => c.Captain))
                {
                    Console.WriteLine($"Your Captain {humanPlayer.Name} is gone");

                    Crew newCaptain = humanPlayer.PlayerCrew.OrderByDescending(c => c.Loyalty).FirstOrDefault();
                    if (newCaptain != null)
                    {
                        newCaptain.Captain = true;
                        Console.WriteLine($"{newCaptain.Name} is the new captain of {newCaptain.Aff.Name}");
                        humanPlayer.PlayerCrew.ForEach(c => c.DecreaseLoyalty(1));
                    }
                    else
                    {
                        Console.WriteLine("Nobody left to be captain");
                        return;
                    }
                }
                foreach (Player player in game.PlayersInGame.ToList())
                {
                    if (player.PlayerCrew.Count < 1)
                    {
                        Console.WriteLine($"Gang {player.Name} disbanded");
                        game.PlayersInGame.Remove(player);
                    }
                }
                if (game.PlayersInGame.Count <= 1)
                {
                    Console.WriteLine("You defeated all rivals");
                    game.Exit(humanPlayer);
                    break;
                }
                //draw the map of hoods
                City.DrawMap();
                //show menu options
                Console.WriteLine($"Turn:{Turn}");
                Console.WriteLine("--------------------------------------------------------------------------");
                Console.WriteLine($"Faction:{humanPlayer.Name} Cash:${humanPlayer.Cash.ToString("#,0.00")} Respect:{humanPlayer.Respect} \nCrew:{humanPlayer.PlayerCrew.Count()} GunStock:{humanPlayer.GunStock.Count()}");
                Console.WriteLine("--------------------------------------------------------------------------");
                Console.WriteLine("| MENU |");
                Console.WriteLine("0:Move Crew");
                Console.WriteLine("1:Select Hood");
                Console.WriteLine("2:Select Crew");
                Console.WriteLine("3:Lieutenant Reports");
                Console.WriteLine("4:Black Market");
                Console.WriteLine("5.Raid");
                Console.WriteLine("7.Show the other factions");
                Console.WriteLine("8.Show crew behind bars");
                Console.WriteLine("9.Show crew in hospital");
                Console.WriteLine("10.End Turn");
                Console.WriteLine("123:Exit");
                int choice = Input.ReadInt("Type your choice:");
                switch (choice)
                {
                    case 0:
                       crewManager.MoveCrew(game, humanPlayer);
                        break;
                    case 1:
                        await SelectHood(humanPlayer);
                        break;
                    case 2:
                        crewManager.SelectCrewMenu(game, humanPlayer);
                        break;
                    case 3:
                          crewManager.LieutenantReports(humanPlayer);
                        break;
                    case 4:
                         market.GunMarket(game, humanPlayer);
                        break;
                    case 5:
                          crewManager.Raid(game, humanPlayer);
                        break;
                    case 7:
                        ShowOtherFactions(game);
                        break;
                    case 8:
                        SeePrison(humanPlayer);
                        break;
                    case 9:
                        SeeHospital(humanPlayer);
                        break;
                    case 10:
                        //  EndTurn(game, humanPlayer, market, crewManager, aiManager);
                        break;
                    case 123:
                        gameRunning = Exit(humanPlayer);
                        break;


                    default:
                        Console.WriteLine("Wrong Number");
                        break;
                }
            }

        }
        public async Task SelectHood(Player human)
        {

            //make a list of all the crewmembers in that hood
           

            //show all hoods
            int playerVisibility = 1;

            Console.WriteLine("Hood List:");
            foreach (Hood hood in _db.Hoods.OrderByDescending(h => h.Id))
            {
                Console.WriteLine($"{hood.Id}.{hood.Name}");
            }

            int hoodSelect = Input.ReadInt("Type the index of the hood:");
            //guarantee right input

            while (hoodSelect < _db.Hoods.Min(h => h.Id) || hoodSelect > _db.Hoods.Max(h => h.Id))
            {
                Console.WriteLine("Invalid choice.");
                hoodSelect = Input.ReadInt("Type the index of the hood:");
            }

            Hood hoodSelected = _db.Hoods.FirstOrDefault(h => h.Id == hoodSelect);
            if (hoodSelected == null)
            {
                Console.WriteLine("Hood not founded");
            }
            else
            {
                Console.WriteLine($"{hoodSelected.Name} selected");
                //select the hood based on id

                //add the crewmembers in that hood on the hoodcrew list based on id location


                //if the player have crew in that hood gains more visibility

                foreach (Crew crew in hoodSelected.CrewInHood)
                {
                    if (crew.Aff.Human)
                    {
                        playerVisibility += crew.Snoop;
                    }
                }

                Console.WriteLine($"{hoodSelected.Name} Crew in:");
                //write the list of crew in the hoof
                if (hoodSelected.CrewInHood.Any(c => c.Aff.Human))
                {
                    Console.WriteLine("Your crew in the hood:");

                }

                foreach (Crew crew in hoodSelected.CrewInHood)
                {
                    //if is a human crew will always be writed with the id for select after
                    if (crew.Aff.Human)
                    {
                        Console.WriteLine($"{crew.Id}.{crew}");
                    }
                }
                Console.WriteLine("\nRivals in hood\n");

                foreach (Crew crew in hoodSelected.CrewInHood)
                {
                    if (crew.Aff.Human == false)
                    {
                        //increase the info of non human crew based on intel that are based in the snoop of human crew
                        switch (playerVisibility)
                        {
                            case int visibility when visibility >= 20:
                                Console.WriteLine(crew);  // or any other specific code for this case
                                break;

                            case int visibility when visibility >= 15:
                                Console.WriteLine($"Name:{crew.Name} Aff:{crew.Aff.Name} Gun:{crew.GunEquip}");
                                break;

                            case int visibility when visibility >= 10:
                                Console.WriteLine($"Name:{crew.Name} Aff:{crew.Aff.Name}");
                                break;

                            case int visibility when visibility >= 5:
                                Console.WriteLine($"Affiliation {crew.Aff.Name}");
                                break;

                            case int visibility when visibility < 5:
                                Console.WriteLine("???");
                                break;
                        }
                    }
                }
            }
            Console.ReadKey();

        }
        public bool Exit(Player player)
        {
            Console.WriteLine("Exiting from the game");
            int score = player.Cash + player.PlayerCrew.Count * 100 + player.GunStock.Count * 50;
            Console.WriteLine($"Score:{score}");
            Console.ReadKey();
            return false;
        }
        public async Task EndTurn(Game game, Player player, Market market, CrewManagement crewManager, AiManager aiManager)
        {

            Console.WriteLine("Turn Ended");
            Turn += 1;
            Console.WriteLine("Turn:" + Turn);
            Police();
            PrisonReleases();
            Hospital();
            Console.ReadKey();
            await DistributeHoodProfits();
            market.AlreadyBought = false;
            market.AlreadyOpenMarket = false;
            crewManager.AlreadyOpenReports = false;
            Console.Clear();
            crewManager.RecruitCrew(game, player);
            Console.Clear();
            foreach (Player faction in PlayersInGame)
            {
                foreach (Crew crew in faction.PlayerCrew)
                {
                    crew.AlreadyMovedThisTurn = false;
                }
            }

            aiManager.EnemyAiTurn(game, crewManager);

        }
        private void Police()
        {

            int dice = 0;
            foreach (Player player in PlayersInGame)
            {
                foreach (Crew crew in player.PlayerCrew.ToList())
                {
                    Hood actualHood = crew.Location;
                    dice = _random.Next(1, 10 + 1);
                    if (crew.Heat >= 10)
                    {
                        Console.WriteLine($"{crew.Name} from {crew.Aff.Name} get caught by the narcs");
                        crew.MonthsUnavailable = crew.Heat / 10 * 12;
                        Console.WriteLine($"Condened to {crew.MonthsUnavailable} months in prison ");

                        crew.Status = CrewStatus.InPrison;

                        crew.Loyalty -= 1;
                    }
                    else if (crew.Heat >= 7)
                    {
                        if (dice < 7)
                        {
                            Console.WriteLine($"{crew.Name} from {crew.Aff.Name} get caught by the narcs");
                            crew.MonthsUnavailable = crew.Heat / 7 * 9;
                            Console.WriteLine($"Condened to {crew.MonthsUnavailable} months in prison ");
                            crew.Status = CrewStatus.InPrison;
                            crew.Loyalty -= 1;
                        }
                    }
                    else if (crew.Heat >= 5)
                    {
                        if (dice < 5)
                        {
                            Console.WriteLine($"{crew.Name} from {crew.Aff.Name} get caught by the narcs");
                            crew.MonthsUnavailable = crew.Heat / 5 * 7;
                            Console.WriteLine($"Condened to {crew.MonthsUnavailable} months in prison ");
                            crew.Status = CrewStatus.InPrison;
                            crew.Loyalty -= 1;
                        }
                    }
                    else if (crew.Heat >= 3)
                    {
                        if (dice < 3)
                        {
                            Console.WriteLine($"{crew.Name} from {crew.Aff.Name} get caught by the narcs");
                            crew.MonthsUnavailable = crew.Heat / 3 * 5;
                            Console.WriteLine($"Condened to {crew.MonthsUnavailable} months in prison ");
                            crew.Status = CrewStatus.InPrison;
                            crew.Loyalty -= 1;
                        }
                    }
                }
            }
        }
        private void PrisonReleases()
        {
            foreach (Player player in PlayersInGame)
            {
                foreach (Crew crew in player.PlayerCrew.Where(c => c.Status == CrewStatus.InPrison))
                {
                    crew.MonthsUnavailable -= 1;
                }
            }

            foreach (Player player in PlayersInGame)
            {
                foreach (Crew crew in player.PlayerCrew.Where(c => c.Status == CrewStatus.InPrison).ToList())
                {
                    if (crew.MonthsUnavailable == 0)
                    {
                        crew.Status = CrewStatus.Active;
                        Console.WriteLine($"{crew.Name} from {crew.Aff.Name} get his libery");
                        crew.Heat = crew.Heat / 2;
                    }
                }
            }

        }
        private void Hospital()
        {
            foreach (Player player in PlayersInGame)
            {
                foreach (Crew crew in player.PlayerCrew.ToList())
                {
                    Hood actualHood = crew.Location;
                    if (crew.MonthsUnavailable > 0 && crew.Status == CrewStatus.Active)
                    {

                        crew.Status = CrewStatus.InHospital;

                    }
                }
                if (player.PlayerCrew.Any(c => c.Status == CrewStatus.InHospital))
                {
                    foreach (Crew crew in player.PlayerCrew.Where(c => c.Status == CrewStatus.InHospital).ToList())
                    {
                        if (crew.MonthsUnavailable <= 0)
                        {
                            Console.WriteLine($"{crew.Name} from {crew.Aff.Name} lefted the hospital");
                            crew.Status = CrewStatus.Active;
                        }
                        else
                        {
                            crew.MonthsUnavailable -= 1;
                        }
                    }
                }
            }
        }
        private void SeePrison(Player player)
        {
            if (player.PlayerCrew.Any(c => c.Status == CrewStatus.InPrison))
            {
                foreach (Crew prisoner in player.PlayerCrew.Where(c => c.Status == CrewStatus.InPrison))
                {
                    Console.WriteLine($"{prisoner.Name} have {prisoner.MonthsUnavailable} months left to leave");

                }

            }
            else
            {
                Console.WriteLine("Nobody of your crew is in jail");
            }
            Console.ReadKey();
        }
        private void SeeHospital(Player player)
        {
            if (player.PlayerCrew.Any(c => c.Status == CrewStatus.InHospital))
            {
                foreach (Crew wounded in player.PlayerCrew.Where(c => c.Status == CrewStatus.InHospital))
                {
                    Console.WriteLine($"{wounded.Name} have {wounded.MonthsUnavailable} months left to leave");

                }
            }
            else
            {
                Console.WriteLine("Nobody of your crew is in hospital");
            }
            Console.ReadKey();
        }
        public async Task DistributeHoodProfits()
        {
            Console.WriteLine("\nHood Profit Distribution:");
            bool anyProfitDistributed = false;
            
            foreach (Hood hood in _db.Hoods)
            {
                // Filter all active crew members that are in this specific hood
                // Get all active crews from all players
                List<Crew> crewsInThisHood = PlayersInGame.SelectMany(player => player.PlayerCrew).Where(crew => crew.Location?.Id == hood.Id).ToList();

                if (crewsInThisHood.Count() <= 0)
                {
                    // Console.WriteLine($"No crews in {hood.Name}. No profit generated."); // Too much spam
                    continue; // Skip to next hood if no crews are present
                }

                // Group crews by the player they belong to and sum their hustle
                // Group by Player affiliation
                var playerHustleInHood = crewsInThisHood.GroupBy(crew => crew.Aff).Select(group => new
                {
                    Player = group.Key,
                    TotalHustle = group.Sum(c => c.Hustle)
                }).ToList();

                int totalHustleInHood = playerHustleInHood.Sum(p => p.TotalHustle);

                // Calculate the total profit generated by this hood
                // Using Hood.Value as base and total hustle as a multiplier
                // Adding a constant multiplier to make profits more significant
                int totalHoodProfit = hood.Value * totalHustleInHood * 120;

                if (totalHoodProfit > 0 && totalHustleInHood > 0)
                {
                    anyProfitDistributed = true;
                    Console.WriteLine($"\nProfits for {hood.Name} (Value: ${hood.Value},Total Hustle: {totalHustleInHood})");

                    foreach (var faction in playerHustleInHood)
                    {
                        double playerShare = (double)faction.TotalHustle / totalHustleInHood * totalHoodProfit;
                        faction.Player.Cash += (int)Math.Round(playerShare); // Add profit to player's cash

                        if (faction.Player.Human)
                        {
                            Console.WriteLine($" {faction.Player.Name} earns ${Math.Round(playerShare, 2).ToString("#,0.00")} from {hood.Name} (Hustle:{faction.TotalHustle}).");
                        }
                        // Optionally, add heat to crews in this hood for generating profit
                        foreach (Crew crew in crewsInThisHood.Where(c => c.Aff == faction.Player))
                        {
                            if (crew.Heat > 0 && crew.Heat < 5)
                            {
                                crew.Heat += 1; // Small heat increase, max 10
                            }
                        }
                    }
                }
            }

            if (!anyProfitDistributed)
            {
                Console.WriteLine("No hoods generated profit this turn.");
            }
            Console.ReadKey();
        }
        private void ShowOtherFactions(Game game)
        {
            Console.WriteLine("Rival Factions:");
            foreach (Player faction in game.PlayersInGame)
            {
                if (faction.Human == false)
                {
                    Console.WriteLine($"{faction.Id}.Faction:{faction.Name}");
                    var captain = faction.PlayerCrew.FirstOrDefault(c => c.Captain == true);
                    Console.WriteLine($" Captain:{captain.Name}\n");
                }
            }
            Console.ReadKey();
        }



        public void Dispose()
        {
            // Call the private Dispose method to perform the actual cleanup.
            Dispose(true);

            // This line tells the garbage collector that the finalizer
            // does not need to be run, since we've already done the cleanup.
            GC.SuppressFinalize(this);
        }

        // Private method to handle the core cleanup logic.
        protected virtual void Dispose(bool disposing)
        {
            // Check if the object has already been disposed.
            if (_disposed)
            {
                return;
            }

            // If 'disposing' is true, it means we're in a managed cleanup.
            if (disposing)
            {
                // Release managed resources.
                // The '?' operator ensures this doesn't throw a NullReferenceException
                // if _db somehow was not initialized.
                _db?.Dispose();
            }

            // Release any unmanaged resources here (e.g., file handles, pointers).
            // Since DbContext is a managed resource, we don't have unmanaged
            // resources in this specific case, but this is where they'd go.

            // Set the disposed flag to true.
            _disposed = true;
        }

        // Finalizer (optional, but good for demonstrating the full pattern).
        // It's a fallback that gets called by the garbage collector.
        ~Game()
        {
            Dispose(false);
        }

    }

}
