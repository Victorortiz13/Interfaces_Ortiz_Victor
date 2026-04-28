using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Ortiz_Victor
{
    internal class Game : IGenre // Inherates the IGenre interface
    {
        /// <summary>
        /// Automatic Properties that set automatic values for Esrb, Genre, and Title
        /// </summary>
        public string Esrb { get; set; }

        public string Genre { get; set; }

        public string Title { get; set; }
        // A constructor that takes the string parameters Genre, Esrb and Title and assigns them to their properties
        public Game(string esrbPar, string genrePar, string titlePar)
        {
            Esrb = esrbPar;
            Genre = genrePar;
            Title = titlePar;
        }
        // A public method named letsPlay that prints a message that includes the title value to the console when called 
        public void letsPlay()
        {
            Console.WriteLine($"{Title} is booting up! Lets Play!");
        }
        // A Describe method that returns a message that includes the Title, Genre, and Esrb values to the console when called
        public string Describe()
        {
            return $"{Title} is a {Genre} game, rated {Esrb}.";
        }
    }
}
