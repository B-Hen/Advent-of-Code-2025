using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AdventOfCodeDay4
{
    internal class Program
    {
        static string GetInput()
        {
            string input = File.ReadAllText("text.txt");
            return input;
        }

        static char[,] GetArray()
        {
            string input = GetInput();
            List<string> data = input.Split("\r\n").ToList();

            int x = data[0].Length;
            int y = data.Count;

            char[,] layout = new char[x,y];

            for(int i = 0; i < x; i++)
            {
                for(int j = 0; j < x; j++)
                {
                    layout[i, j] = data[i][j];
                }
            }

            return layout;
        }

        static void CanAccess(int x, int y, char[,] layout, char[,] newLayout)
        {
            newLayout[x, y] = layout[x, y];

            if (layout[x, y] == '.') return;

            int rollsAround = 0;

            //Top-Left
            if(x - 1 >= 0 && y - 1 >= 0)
            {
                if (layout[x-1, y-1] == '@') rollsAround++;
            }

            //Top-Middle
            if (x + 0 >= 0 && y - 1 >= 0)
            {
                if (layout[x, y-1] == '@') rollsAround++;
            }

            //Top-Right
            if (x + 1 < layout.GetLength(0) && y - 1 >= 0)
            {
                if (layout[x+1, y-1] == '@') rollsAround++;
            }

            //Middle-Left
            if (x - 1 >= 0 && y + 0 >= 0)
            {
                if (layout[x-1, y] == '@') rollsAround++;
            }

            //Middle-Right
            if (x + 1 < layout.GetLength(0) && y + 0 >= 0)
            {
                if (layout[x+1, y] == '@') rollsAround++;
            }

            //Bottom-Left
            if (x - 1 >= 0 && y + 1 < layout.GetLength(1))
            {
                if (layout[x-1, y+1] == '@') rollsAround++;
            }

            //Bottom-Middle
            if (x + 0 >= 0 && y + 1 < layout.GetLength(1))
            {
                if (layout[x, y+1] == '@') rollsAround++;
            }

            //Bottom-Right
            if (x + 1 < layout.GetLength(0) && y + 1 < layout.GetLength(1))
            {
                if (layout[x+1, y+1] == '@') rollsAround++;
            }

            if (rollsAround < 4)
            {
                newLayout[x, y] = 'X';
            }
        }

        static void RollsToAccess(char[,] layout)
        {
            char[,] newLayout = new char[layout.GetLength(0), layout.GetLength(1)];

            for (int i = 0; i < layout.GetLength(0); i++)
            {
                for (int j = 0; j < layout.GetLength(1); j++)
                {
                    CanAccess(i, j, layout, newLayout);
                }
            }

            for (int i = 0; i < layout.GetLength(0); i++)
            {
                for (int j = 0; j < layout.GetLength(1); j++)
                {
                    layout[i, j] = newLayout[i, j];
                }
            }
        }

        static int TotalAccess(char[,] layout)
        {
            int total = 0;
            string data = "";

            for(int x = 0; x < layout.GetLength(0); x++)
            {
                for(int y = 0; y < layout.GetLength(1); y++)
                {
                    if (layout[x, y] == 'X') total++;
                    data += layout[x, y].ToString();
                }

                Console.WriteLine(data + "\n");
                data = "";
            }

            for (int x = 0; x < layout.GetLength(0); x++)
            {
                for (int y = 0; y < layout.GetLength(1); y++)
                {
                    if (layout[x, y] == 'X') layout[x, y] = '.';
                }
            }

            return total;
        }

        static int MoveForkLift(char[,] layout)
        {
            RollsToAccess(layout);
            int total = TotalAccess(layout);

            if(total == 0)
            {
                return 0;
            }
            else
            {
                return MoveForkLift(layout) + total;
            }
        }

        static void Main(string[] args)
        {
            char[,] layout = GetArray();
            int total = MoveForkLift(layout);
            Console.WriteLine("Total numbers of rolls to access: " + total);
        }
    }
}