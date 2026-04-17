using Labb_2.Service;

namespace Labb_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunGameRun();            
        }
        static void RunGameRun()
        {
            Game game = new Game();
            game.Welcome();
        }
    }
}
