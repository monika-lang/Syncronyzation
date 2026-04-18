using System.ComponentModel.Design;
using System.Numerics;

namespace Sync
{
    internal class Program
    {
        protected static int origRow;
        protected static int origCol;
        public static volatile bool pause = false;

        protected static void WriteAt(string s, int x, int y)
        {
            try
            {
                string[] lines = s.Split('\n');

                for (int i = 0; i < lines.Length; i++)
                {
                    Console.SetCursorPosition(origCol + x, origRow + y + i);
                    Console.Write(lines[i]);
                }
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.Clear();
                Console.WriteLine(e.Message);
            }
        }

        static void Main(string[] args)
        {
            string[] movement =
            {
@"  0  
 /|\ 
 / \ ",

@"  0  
  |  
  |  ",

@" \0/ 
  |  
 / \ ",
@"    
  0
 / \",
@"     
     
     "
        };



            Console.Clear();
            origRow = Console.CursorTop;
            origCol = Console.CursorLeft;
            int x = 10;
            int y = 10;

            WriteAt(movement[0], x, y);
            bool running = true;
            Task Player = new Task(() =>
{
int move = 0;
int movement_x = x;
int movement_y = y;
bool jumping = false;
bool falling = false;
bool crouch = false;
int max_jump = 5;
int jump = 0;
    while (running)
    {

        if (Console.KeyAvailable && !jumping && !falling)
        {
            var keyInfo = Console.ReadKey(true);
            Console.ForegroundColor = ConsoleColor.White;
            if (keyInfo.Key == ConsoleKey.A && !pause)
            {
                if (x - 6 > 0)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        WriteAt(movement[4], movement_x, movement_y);
                        movement_x -= 2;
                        if (!crouch)
                        {
                            if (move == 0)
                                WriteAt(movement[++move], movement_x, movement_y);
                            else
                                WriteAt(movement[--move], movement_x, movement_y);
                        }
                        else
                        {
                            WriteAt(movement[3], movement_x, movement_y);
                        }
                        Thread.Sleep(100);
                    }
                }
            }
            else if (keyInfo.Key == ConsoleKey.D && !pause)
            {




                for (int i = 0; i < 2; i++)
                {
                    WriteAt(movement[4], movement_x, movement_y);
                    movement_x += 2;
                    if (!crouch)
                    {
                        if (move == 0)
                            WriteAt(movement[++move], movement_x, movement_y);
                        else
                            WriteAt(movement[--move], movement_x, movement_y);
                    }
                    else
                    {
                        WriteAt(movement[3], movement_x, movement_y);
                    }
                    Thread.Sleep(100);
                }


            }
            else if (keyInfo.Key == ConsoleKey.W && !pause)
            {


                if (!jumping && !falling) jumping = true;


            }

            else if (keyInfo.Key == ConsoleKey.S && !pause)
            {
                WriteAt(movement[4], movement_x, movement_y);

                if (!crouch)
                {
                    crouch = true;

                    WriteAt(movement[3], movement_x, movement_y);
                }
                else
                {
                    crouch = false;
                    WriteAt(movement[0], movement_x, movement_y);
                }

            }

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                pause = !pause;
            }
        }
        else if (jumping)
        {
            WriteAt(movement[4], movement_x, movement_y - jump);
            jump++;

            if (jump <= max_jump)
            {
                if (!crouch)
                {
                    WriteAt(movement[2], movement_x, movement_y - jump);
                }
                else
                {
                    WriteAt(movement[3], movement_x, movement_y - jump);
                }

            }
            else
            {
                jumping = false;
                jump--;
                falling = true;


            }


            Thread.Sleep(100);

        }
        else if (falling)
        {
            WriteAt(movement[4], movement_x, movement_y - jump);
            jump--;
            if (jump > 0)
            {
                if (!crouch)
                {
                    WriteAt(movement[2], movement_x, movement_y - jump);
                }
                else
                {
                    WriteAt(movement[3], movement_x, movement_y - jump);
                }
            }
            else
            {
                jump = 0;
                falling = false;

                if (!crouch)
                {
                    WriteAt(movement[0], movement_x, movement_y - jump);
                }
                else
                {
                    WriteAt(movement[3], movement_x, movement_y - jump);
                }
            }
        }
    }
});
            string cloud = @"
      .--.      .--.
   .-(    )----(    )-.
  (___.__)      (___.__)";

            string[] cloud_lines = cloud.Split('\n');
            int space = cloud_lines[2].Length;


            Task Background = new Task(() =>
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                for (int i = 0; i < 5; i++)
                {
                    WriteAt(cloud, (i * space), 0);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                }
                


                Random r = new Random();

                List<Task> rain = new List<Task>();

                int character_height = movement[0].Split('\n').Length;

                Console.ForegroundColor = ConsoleColor.Green;
                for (int i = 0; i < Console.BufferWidth; i++) {
                    WriteAt("-", i, y + character_height + 1);
                }
                Console.ResetColor();

                while (running && !pause)
                {
                    int cloud = r.Next(5);

                    int tear_place = r.Next(space);

                    rain.Add(Task.Run(() =>
                    {
                        for (int i = cloud_lines.Length + 1; i < y + character_height + 1; i++)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            WriteAt("|", cloud * space + tear_place, i);
                            Thread.Sleep(100);
                            Console.ForegroundColor = ConsoleColor.White;
                            WriteAt(" ", cloud * space + tear_place, i);
                        }
                    }));
                    Thread.Sleep(r.Next(100, 3000));
                }
            });

            Player.Start();
            Background.Start();

            Task.WaitAll(Player, Background);

        }
    }
}
