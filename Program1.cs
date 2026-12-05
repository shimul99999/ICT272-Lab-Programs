// TigerSoccerClub - Mehedi Hassan Shimul 20036845
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program1
{
    class TigerSoccerClub
    {
        static void Main(string[] args)
        {
            // Declare variables
            string teamName = "Tiger Soccer Club";
            int numberOfPlayers = 11;
            bool isChampion = true;

            // Display team information
            Console.WriteLine("Welcome to " + teamName);
            Console.WriteLine("Number of players: " + numberOfPlayers);

            // Check whether the team is a champion
            if (isChampion)
            {
                Console.WriteLine(teamName + " is the current champion!");
            }
            else
            {
                Console.WriteLine(teamName + " is not the champion yet.");
            }

            Console.ReadLine();
        }
    }
}
