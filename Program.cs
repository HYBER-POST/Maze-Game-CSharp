﻿using test.Yebatoriya;

const String p = "\x1b[96m@\x1b[0m";
const String w = "\x1b[90m█\x1b[0m";
const String k = "\x1b[92mK\x1b[0m";
const String c = "\x1b[93mC\x1b[0m";
const String v = "\x1b[90m░\x1b[0m";
const String d = "\x1b[95mD\x1b[0m";
const String f = "\x1b[97m#\x1b[0m";
const String e = "�";

List < List<string> > maze = [
    [w,w,w,w,w,w,w,w,w],
    [w,p,v,v,v,d,v,c,w],
    [w,v,v,k,v,d,v,v,w],
    [w,c,c,c,v,d,v,f,w],
    [w,w,w,w,w,w,w,w,e],
];

(int y, int x, bool hasKey, int coins) player = (1,1, false,0);
(int y, int x) next = (1,1);
int allCoins = maze.SelectMany(_ => _).Count(i => i == c);

void movePlayer()
{
    maze[player.y][player.x] = v;
    maze[next.y][next.x] = p;
    player.y = next.y;
    player.x = next.x;
}

for (;;)
{
    Console.Clear();
    foreach (var y in maze)
    {
        Console.WriteLine(String.Concat(y));
    }

    next.y = player.y; 
    next.x = player.x;

    var key = Console.ReadKey(true).Key;

    if (key == ConsoleKey.W) next.y--;
    else if (key == ConsoleKey.S) next.y++;
    else if (key == ConsoleKey.A) next.x--;
    else if (key == ConsoleKey.D) next.x++;
    else if (key == ConsoleKey.Escape) break;
    else continue;

    var nextCell = maze[next.y][next.x];
    if (nextCell == v) movePlayer();
    else if (nextCell == d && player.hasKey)
    {
        movePlayer();
        player.hasKey = false;
    }
    else if (nextCell == f)
    {
        Console.WriteLine("Победа!");
        int moneyPercent = (int)((double)player.coins / allCoins * 100);
        Console.WriteLine($"Монет: {player.coins} из {allCoins} ({moneyPercent}%)");

        break;
    }
    else if (nextCell == k)
    {
        player.hasKey = true;
        maze[next.y][next.x] = v;
    }
    else if (nextCell == c)
    {
        player.coins++;
        movePlayer();
    }
    else if (nextCell == e)
    {
        Console.Clear();
        Yebatoriya._0xdaf069cd82();
        break;
    }
}