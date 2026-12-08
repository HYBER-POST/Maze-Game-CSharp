﻿List < List<string> > maze = [
    ["█","█","█","█","█","█","█","█","█"],
    ["█","@","░","░","░","D","░","C","█"],
    ["█","░","░","K","░","D","░","░","█"],
    ["█","C","C","C","░","D","░","#","█"],
    ["█","█","█","█","█","█","█","█","█"],
];

(int y, int x, bool hasKey, int coins) player = (1,1, false,0);
(int y, int x) next = (1,1);
int allCoins = maze.SelectMany(_ => _).Count(c => c == "C");

for (;;)
{
    Console.Clear();
    foreach (var y in maze)
    {
        foreach (var x in y)
        {
            Console.Write(x);
        }
        Console.Write("\n");
    }

    next.y = player.y; 
    next.x = player.x;

    var key = Console.ReadKey(true).Key;

    if (key == ConsoleKey.W) next.y--;
    else if (key == ConsoleKey.S) next.y++;
    else if (key == ConsoleKey.A) next.x--;
    else if (key == ConsoleKey.D) next.x++;
    else continue;

    var nextCell = maze[next.y][next.x];
    if (nextCell == "░") {
        maze[player.y][player.x] = "░";
        maze[next.y][next.x] = "@";
        player.y = next.y;
        player.x = next.x;
    }
    else if (nextCell == "D" && player.hasKey)
    {
        maze[player.y][player.x] = "░";
        maze[next.y][next.x] = "@";
        player.y = next.y;
        player.x = next.x;
        player.hasKey = false;
    }
    else if (nextCell == "#")
    {
        Console.WriteLine("Победа!");
        int moneyPercent = (int)((double)player.coins / allCoins * 100);
        Console.WriteLine($"Монет: {player.coins} из {allCoins} ({moneyPercent}%)");

        break;
    }
    else if (nextCell == "K")
    {
        player.hasKey = true;
        maze[next.y][next.x] = "░";
    }
    else if (nextCell == "C")
    {
        player.coins++;
        maze[player.y][player.x] = "░";
        maze[next.y][next.x] = "@";
        player.y = next.y;
        player.x = next.x;
    }
}