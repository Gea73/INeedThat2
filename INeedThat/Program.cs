
// See https://aka.ms/new-console-template for more information
using INeedThat;


    Console.Title = "INeedThat";
    using (Game game = new Game())
    {
        //create the players
        await game.CreatePlayers(game);
        //create the hoods
        await game.CreateMap(game);
        //start the loop game menu
        await game.Menu(game);
    }


