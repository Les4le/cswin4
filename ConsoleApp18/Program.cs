
using System.Timers;
using Timer = System.Timers.Timer;

namespace ConsoleApp18
{
    internal class Program
    {
        private static System.Timers.Timer timer;

        static void Main()
        {
            timer = new System.Timers.Timer(1000);
            Console.CursorVisible = false;

            timer = new Timer(1000);
            timer.Elapsed += OnTimedEvent;
            timer.Start();

            Console.ReadKey();
        }

        private static void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            Console.SetCursorPosition(0, 0);
            Console.Write("Поточний час: " + DateTime.Now.ToString("HH:mm:ss"));
        }
    }
}
