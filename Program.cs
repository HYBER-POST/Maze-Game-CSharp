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
for (;;) {
    Console.Clear();
    maze.ForEach((y) => {
        y.ForEach((x) => {
            Console.Write(x);
        });
        Console.Write("\n");
    });

    string? move = Console.ReadLine();
    if (move == "d")
        {
            string next = maze[player["y"]][player["x"]+1];
            if (next == "░")
            {
                maze[player["y"]][player["x"]] = "░";
                maze[player["y"]][player["x"]+1] = "@";
                player["x"]++;
            }
            if (next == "#")
                {
                    Console.WriteLine("Победа!");
                    break;
                }
        }
    if (move == "a")
        {
            string next = maze[player["y"]][player["x"]-1];
            if (next == "░")
            {
                maze[player["y"]][player["x"]] = "░";
                maze[player["y"]][player["x"]-1] = "@";
                player["x"]--;
            }
            if (next == "#")
                {
                    Console.WriteLine("Победа!");
                    break;
                }
        }
    if (move == "w")
        {
            string next = maze[player["y"]-1][player["x"]];
            if (next == "░")
            {
                maze[player["y"]][player["x"]] = "░";
                maze[player["y"]-1][player["x"]] = "@";
                player["y"]--;
            }
            if (next == "#")
                {
                    Console.WriteLine("Победа!");
                    break;
                }
        }
    if (move == "s")
        {
            string next = maze[player["y"]+1][player["x"]];
            if (next == "░")
            {
                maze[player["y"]][player["x"]] = "░";
                maze[player["y"]+1][player["x"]] = "@";
                player["y"]++;
            }
            if (next == "#")
                {
                    Console.WriteLine("Победа!");
                    break;
                }
        }
} 