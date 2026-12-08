namespace ClassObjectMethods
{
    public class Player
    {
        // TODO 1: instance fields playerName, level, health
        // TODO 2: default constructor that only prints "Default constructor has been called"
        // TODO 3: parameterized constructor setting all three fields

        public string PlayerName = "Unknown";
        public int Level = 1;
        public int Health = 100;
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        public Player(string playerName, int level, int health)
        {
            PlayerName = playerName;
            Level = level;
            Health = health;
        }
    }
}