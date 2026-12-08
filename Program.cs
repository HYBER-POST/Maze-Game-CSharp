List < List<string> > maze = [
    ["@", "░", "░", "█"],
    ["█", "█", "░", "█"],
    ["█", "░", "░", "█"],
    ["█", "░", "█", "█"],
    ["█", "#", "█", "█"],
];
(int y, int x) player = (0,0);
(int y, int x) next = (0,0);

for (;;)
{
    Console.Clear();
    foreach (var y in maze)
    {
        Console.WriteLine(String.Concat(y));
    }

    next = player;

    string? key = Console.ReadLine();

    if (key == "w") next.y--;
    else if (key == "s") next.y++;
    else if (key == "a") next.x--;
    else if (key == "d") next.x++;
    else continue;

    var nextCell = maze[next.y][next.x];
    if (nextCell == "░") {
        maze[player.y][player.x] = "░";
        maze[next.y][next.x] = "@";
        player.y = next.y;
        player.x = next.x;
    }
    else if (nextCell == "#")
    {
        Console.WriteLine("Победа!");
        break;
    }
}