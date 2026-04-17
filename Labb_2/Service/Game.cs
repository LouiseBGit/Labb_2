using Labb_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2.Service
{
    internal class Game
    {
        //lista som innehåller alla olika bilar som deltar
        public List<Car> Cars = new List<Car>();
        //vinnaren är inte satt från början. ? betyder att den får vara null sålänge
        public Car? winner = null;
        //används till lock --> lockObjekt är låset som skyddar datan
        public object lockObject = new object();
        
        //konstruktor som körs när racet skapas
        public Game()
        {
            //skapar bilar (bil-objekt) + skickar med referens till Game (this)
            //varje bil kan därmed kommunicera med racet (ex sätta vinnaren)
            var volvo = new Car("Volvo", this);
            var saab = new Car("Saab", this);
            
            //Game lyssnar på varje bils event
            //+= betyder att metoden CarEvents() kopplas till eventet när Car anropar Invoke
            volvo.CarEvent += CarEvents;
            saab.CarEvent += CarEvents;

            //lägger till bil i listan med bilar så de kan delta i racet
            Cars.Add(volvo);
            Cars.Add(saab);
        }

        public void Welcome()
        {
            Console.WriteLine("Välkommen till racet mellan: ");
            foreach (var car in Cars)
            {
                Console.WriteLine($"{car.Name}");
            }

            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("Tryck enter för att starta racet och enter igen för att visa bilarnas status:");
            string? startInput = Console.ReadLine();
            StartRace();
        }


        public void StartRace()
        {
            ////skapar en lista med tasks (en task per bil)
            //List<Task> tasks = new();

            //skapar en lista med trådar (en tråd per bil -tråd 1 och tråd 2)
            List<Thread> threads = new List<Thread>();

            //task.run(() =>
            //{
            //    while (winner == null)
            //    {
            //        var input = console.readline();
            //        if (input.tolower() == "status")
            //        {
            //            showcarstatus();
            //        }
            //    }
            //});

            //skapar en separat tråd (tråd 3) för input
            Thread inputThreds = new Thread(() =>
            {
                //loop tills någon vunnit
                while (winner == null)
                {
                    //blockerar vanligtvis tråden tills input skrivs, men inte i egen tråd
                    string? input = Console.ReadLine();
                    if (input?.ToLower() == "")
                    {
                        ShowCarStatus();
                    }
                }
            });
            //statar tråden så den går parallellt med tråd 1 och tråd 2
            inputThreds.Start();

            //loopar igenom listan med bilar
            foreach (var car in Cars)
            {
                ////startar varje bil i egen task (tråd)
                ////car.RunRace() körs parallellt med bilarna
                ////sparar varje task i listan för att hålla koll på varje task (varje bils individuella del)
                //tasks.Add(Task.Run(() => car.RunRace()));

                //skapar ny tråd som kopplas till car.RunRace()
                //egen logik till varje bil i var sin tråd, parallellt
                Thread thread = new Thread(car.RunRace);
                //sparar tråden i lista
                threads.Add(thread);
                //startar tråden
                thread.Start();
            }

            //loopar igenom alla bilar
            foreach (var thread in threads)
            {
                //vänta tills alla bilar(trådar) är klara
                thread.Join();
            }
            
            ////väntar tills alla tasks (bilar) är klara innan programmet går vidare
            ////WaitAll behöver en array -därför ToArrar()
            //Task.WaitAll(tasks.ToArray());
        }

        //metod för att ta emot meddelanden från bilarna via event
        //körs varje gång en bil anropar CarEvent
        //visar info i konsollen
        public void CarEvents(string message)
        {
            Console.WriteLine(message);
        }

        public void setWinnerCar(Car car)
        {
            //bara en tråd i taget får vara i detta kodblock
            lock (lockObject)
            {
                if(winner == null)
                {
                    winner = car;
                    Console.WriteLine($"Vinnaren av detta race är {car.Name}");
                }
            }
        }
        public void ShowCarStatus()
        {
            foreach (var car in Cars)
            {
                Console.WriteLine($"{car.Name} kör i {car.Speed} km/h och har kommit {car.Position} meter");
            }
        }

    }
}
