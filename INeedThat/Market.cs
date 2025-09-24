using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INeedThat
{
    public class Market
    {

        public int lastDice = 0;
        public int lastQuantity = 0;
        public bool AlreadyOpenMarket = false;
        public bool AlreadyBought = false;
        private readonly GameDbContext _db;

        public Market(GameDbContext db)
        {
            _db = db;
        }
        public async Task GunMarket(Game game, Player player)
        {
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
            if (AlreadyBought)
            {
                Console.WriteLine("You already bought this turn");
            }
            else
            {

                Random rand = new Random();
                int dice = AlreadyOpenMarket ? lastDice : rand.Next(1, 12 + 1);
                int quantity = AlreadyOpenMarket ? lastQuantity : rand.Next(1, 20 + 1);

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
                Console.WriteLine("Gun available in the market");

                Console.WriteLine($"{quantity}x {gunName}");
                Console.WriteLine($"Costing: ${totalCost}");
                Console.WriteLine("Buy?");
                int choice = Input.YesorNoInput();

                switch (choice)
                {
                    case 1 when player.Cash >= totalCost:
                        {
                            
                            _db.Players.Update(player);
                            player.Cash -= totalCost;


                            for (int i = 1; i <= quantity; i++)
                            {
                                var gun = new Gun(gunName, gunPower, player);
                                player.GunStock.Add(gun);
                                
                            }
                            
                            Console.WriteLine($"{quantity} {gunData.name} bought for {totalCost}");
                            AlreadyBought = true;
                            await _db.SaveChangesAsync();
                            break;

                        }
                    case 1:
                        Console.WriteLine("You don't have the money");
                        AlreadyOpenMarket = true;
                        lastDice = dice;
                        lastQuantity = quantity;
                        break;
                    case 2:
                        Console.WriteLine("Nothing done");
                        AlreadyOpenMarket = true;
                        lastDice = dice;
                        lastQuantity = quantity;
                        break;

                    default:
                        Console.WriteLine("Invalid value");
                        break;
                }
                Console.ReadKey();
            }
        }
    }
}
