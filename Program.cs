using System.Reflection.Metadata.Ecma335;

List < List<string> > maze = [
    ["@", "░", "░", "█"],
    ["█", "█", "░", "█"],
    ["█", "░", "░", "█"],
    ["█", "░", "█", "█"],
    ["█", "#", "█", "█"],
];
var player = new Dictionary<string,int> 
{
    ["x"] = 0,
    ["y"] = 0
};
var next = new Dictionary<string,int> 
{
    ["x"] = 0,
    ["y"] = 0
};

for (;;)
{
    Console.Clear();
    foreach (var y in maze)
    {
        Console.WriteLine(String.Concat(y));
    }

    next["y"] = player["y"];
    next["x"] = player["x"];

    string? key = Console.ReadLine();

    if (key == "w") next["y"]--;
    else if (key == "s") next["y"]++;
    else if (key == "a") next["x"]--;
    else if (key == "d") next["x"]++;
    else continue;

    var nextCell = maze[next["y"]][next["x"]];
    if (nextCell == "░") {
        maze[player["y"]][player["x"]] = "░";
        maze[next["y"]][next["x"]] = "@";
        player["y"] = next["y"];
        player["x"] = next["x"];
    }
    else if (nextCell == "#")
    {
        Console.WriteLine("Победа!");
        break;
    }
}