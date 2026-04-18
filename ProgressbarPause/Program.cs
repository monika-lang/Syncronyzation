namespace PROGRESSBAR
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
                Console.SetCursorPosition(origCol + x, origRow + y);
                Console.Write(s);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.Clear();
                Console.WriteLine(e.Message);
            }
        }

        public static async void PROGRESSBAR(int row, CancellationToken token)
        {
            Random r = new Random(Guid.NewGuid().GetHashCode());
            List<ConsoleColor> colors = Enum.GetValues<ConsoleColor>().ToList();
            List<ConsoleColor> imp_colors = new List<ConsoleColor>();

            foreach (ConsoleColor color in colors)
            {
                if (color != ConsoleColor.Black)
                {
                    imp_colors.Add(color);
                }
            }
            int baseDelay = r.Next(50, 400);
            ConsoleColor random_color = imp_colors[r.Next(0, imp_colors.Count)];

            int width = 50;
            try
            {
                for (int percent = 0; percent <= 100; percent++)
                {
                    while (pause)
                    {
                        Thread.Sleep(1);
                        token.ThrowIfCancellationRequested();
                    }

                    int progress = percent * width / 100;

                    lock (Console.Out)
                    {
                        Console.BackgroundColor = random_color;

                        for (int j = 0; j < progress; j++)
                            WriteAt(" ", j, row);

                        Console.ForegroundColor = random_color;
                        Console.BackgroundColor = ConsoleColor.Black;
                        WriteAt($"{percent}%", width, row);
                    }
                    token.ThrowIfCancellationRequested();
                    Thread.Sleep(baseDelay);
                }
            }
            catch
            {
                return;
            }
            
        }



        static void Main(string[] args)
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            var token = cts.Token;
            Console.Clear();
            origRow = Console.CursorTop;
            origCol = Console.CursorLeft;

            List<Task> tasks = new List<Task>();

            Console.WriteLine("Enter the ammount of progress bars you wish to have: ");
            int ammount = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
            int number = 1;
            for (int i = 0; i < ammount; i++)
            {
                tasks.Add(Task.Run(async () => PROGRESSBAR(number, token)));
                Thread.Sleep(100);
                number++;
            }
            bool running = true;
            Task.Run(async () =>
            {
                while (running)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey();
                        if (key.Key == ConsoleKey.Spacebar)
                        {
                            if (pause) pause = false;
                            else pause = true;
                        }
                        else if (key.Key == ConsoleKey.Escape) { 
                            cts.Cancel();
                        }
                    }
                }
            });

            Task.WaitAll(tasks.ToArray());

            running = false;

            Console.SetCursorPosition(0, 2 + ammount);
            Console.ResetColor();
        }
    }
}
