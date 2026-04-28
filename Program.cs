namespace Interfaces_Ortiz_Victor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // creates a object from the Game class and assaigns new values for the Esrb, Genre, and Title values
            Game gGame = new Game("E", "Tower Defense", "The Battle Cats");
            // Calls and prints the Describe method from the Game class using the gGame object
            Console.WriteLine(gGame.Describe());
            // calls the letsPlay method method from the Game class using the gGame object
            gGame.letsPlay();
            // creates a object from the Movie class and assaigns new values for the Esrb, Genre, and Title values
            Movie gMovie = new Movie("E", "Fantasy", "Spirited Away");
            // Calls and prints the Describe method from the Movie class using the gMovie object
            Console.WriteLine(gMovie.Describe());
            // Calls the MovieStart method method from the Movie class using the gMovie object
            gMovie.MovieStart();
        }
    }
}
  