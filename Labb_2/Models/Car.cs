using Labb_2.Enum;
using Labb_2.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2.Models
{
    internal class Car
    {
        //om bilen
        public string Name { get; set; }
        public int Speed { get; set; }
        public int Position { get; set; }

        //beskriver bilens status via enum CarStatus
        public CarStatus Status { get; set; }

        //bilen skickar information till Game-klassen
        //skickar med en text (<string>)
        //andra klasser lyssnar på eventet med "+="
        //alla som lyssnar får meddelandet
        public event Action<string> CarEvent;

        //varje bil har en koppling till racet i klassen Game
        public Game game;

        //konstruktor, när en ny bil skapas
        public Car(string name, Game game)
        {
            Name = name;
            Speed = 120;
            Position = 0;
            Status = CarStatus.Driving;
            //referens till game-klassen. kommunikation bil --> racet
            this.game = game;
        }

        public void RunRace()
        {
            Random randomEvent = new();
            bool finish = false;
            Position = 0;
            while (!finish)
            {
                //bilen kör baserat på hastighet
                Position += Speed; 
                //uppdatering om bilens status
                //?.Invoke skickar meddelandet till alla som lyssar. ? =annars till ingen
                CarEvent?.Invoke($"{Name} är på {Position} meter");
                //slumpa event. Sannorlikhet att något händer är 1-50
                int randomize = randomEvent.Next(1, 51);
                //sannorlikhet 1/50
                if (randomize == 1)
                {
                    Status = CarStatus.Broken;
                    Speed = 0;
                    CarEvent?.Invoke($"{Name} har slut på bränsle...");
                    Thread.Sleep(2500);
                    Speed = 120;
                    Status = CarStatus.Driving;
                }
                //sanorlikhet 2/50
                else if (randomize <= 3)
                {
                    Status = CarStatus.Broken;
                    Speed = 0;
                    CarEvent?.Invoke($"{Name} har fått punktering...");
                    Thread.Sleep(5000);
                    Speed = 120;
                    Status = CarStatus.Driving;
                }
                //sannorlikhet 5/50
                else if (randomize <= 8)
                {
                    Status = CarStatus.Broken;
                    Speed = 0;
                    CarEvent?.Invoke($"{Name} har smällt med en trana...");
                    Thread.Sleep(10000);
                    Speed = 120;
                    Status = CarStatus.Driving;
                }
                //sannorlikhet 5/50
                else if (randomize <= 18)
                {
                    Status = CarStatus.Broken;
                    Speed -= 1;
                    CarEvent?.Invoke($"{Name} har motorfel...");
                }

                //villkor, om bilen är 5000 meter eller längre är den i mål
                if (Position >= 5000)
                {
                    finish = true;
                    CarEvent?.Invoke($"{Name} är i MÅL!");
                    game.setWinnerCar(this);
                }

                Thread.Sleep(1000);
            }
        }
    }
}
