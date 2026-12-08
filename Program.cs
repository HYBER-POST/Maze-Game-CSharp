List < List<string> > maze = [
    ["█","█","█","█","█","█","█","█","█"],
    ["█","@","░","░","░","D","░","░","█"],
    ["█","░","░","K","░","D","░","░","█"],
    ["█","░","░","░","░","D","░","#","█"],
    ["█","█","█","█","█","█","█","█","█"],
];
(int y, int x, bool hasKey) player = (1,1, false);
(int y, int x) next = (1,1);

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
        break;
    }
    else if (nextCell == "K")
    {
        player.hasKey = true;
        maze[next.y][next.x] = "░";
    }
}