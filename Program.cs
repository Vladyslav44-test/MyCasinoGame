using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCasinoGame
{
    internal class Program
    {
        private static Random random = new Random();
        private static double odds = .65;
        private static double oddsAdding = 0.05;
        private static Guy[] players = new Guy[1];
        private static int playerNumber = 1;
        private static int potStorage = 0;
        private static int lastAmount = 0;

        static void Main(string[] args)
        {
            string enteredPLayerNumber = "";
            string enteredPlayerName = "";
            string lastPlayerName = "";
            string enteredAmount = "";
            byte currentPlayers = 0;

            Console.WriteLine($"Welcome to the casino. The starter odds are {odds}.");
            Console.WriteLine($"For each player, {oddsAdding} will added to the odds.");

            do
            {
                Console.Write("Enter the number of players (maximum 9): ");
                enteredPLayerNumber = Console.ReadLine();
                if (int.TryParse(enteredPLayerNumber, out int playersNumber))
                {
                    if (playerNumber <= 0)
                    {
                        Console.WriteLine("Please enter the valid number of players.");
                        enteredPLayerNumber = "";
                    }
                    else
                    {
                        players = new Guy[playerNumber];
                        playerNumber = playersNumber;
                    }
                }
                else
                {
                    Console.WriteLine("PLease enter the valid number of players.");
                    enteredPLayerNumber = "";
                }
            } while (enteredPLayerNumber == "");

            for (int i = 0; i < playerNumber; i++)
            {
                do
                {
                    Console.Write($"Enter the name for the player {i + 1}: ");
                    enteredPlayerName = Console.ReadLine();
                    if (enteredPlayerName == "")
                    {
                        Console.WriteLine($"Please enter the name for the player {i + 1}.");
                    }
                    else if (enteredPlayerName == lastPlayerName)
                    {
                        Console.WriteLine($"Please enter the valid name for the player {i + 1}.");
                        enteredPlayerName = "";
                    }
                    else
                    {
                        lastPlayerName = enteredPlayerName;
                        players[i] = new Guy() { Name = enteredPlayerName, Cash = 100 };
                        odds += oddsAdding;
                    }
                } while (enteredPlayerName == "");
                enteredPlayerName = "";
            }
            Console.WriteLine($"The ending odds are {odds}");

            if (playerNumber == 1)
            {
                while (players[0].Cash > 0)
                {
                    players[0].WriteMyInfo();
                    Console.Write("How much do you want to bet: ");
                    string howMuch = Console.ReadLine();
                    if (int.TryParse(howMuch, out int amount))
                    {
                        if (amount <= players[0].Cash)
                        {
                            int pot = players[0].GiveCash(amount) * 2;
                            if (pot > 0)
                            {
                                if (random.NextDouble() > odds)
                                {
                                    players[0].ReceiveCash(pot);
                                    Console.WriteLine($"You win {pot}.");
                                }
                                else
                                {
                                    Console.WriteLine("Bad luck, you lose.");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Please enter the valid amount.");
                    }
                }
                Console.WriteLine("The house always wins.");
            }
            else
            {
                while (true)
                {
                    foreach (Guy player in players)
                    {
                        if (player.Cash > 0)
                        {
                            player.WriteMyInfo();
                            do
                            {
                                Console.Write("How much do you want to bet: ");
                                enteredAmount = Console.ReadLine();
                                if (int.TryParse(enteredAmount, out int amount))
                                {
                                    if (amount < player.Cash)
                                    {
                                        Console.WriteLine("Please enter the valid amount.");
                                        enteredAmount = "";
                                    }
                                    lastAmount = amount;
                                }
                                else
                                {
                                    Console.WriteLine("Please enter the valid amount.");
                                    enteredAmount = "";
                                }
                            } while (enteredAmount == "");
                            potStorage += player.GiveCash(lastAmount);
                            if (random.NextDouble() > odds)
                            {
                                Console.WriteLine($"You win {potStorage}.");
                                player.ReceiveCash(potStorage);
                                potStorage = 0;
                            }
                            else
                            {
                                Console.WriteLine("Bad luck, you lose.");
                                if (player.Cash <= 0)
                                {
                                    Console.WriteLine($"The player {player.Name} lost.");
                                }
                            }
                            currentPlayers++;
                        }
                    }
                    if (currentPlayers == 1)
                    {
                        foreach (Guy player in players)
                        {
                            if (player.Cash > 0)
                            {
                                Console.WriteLine($"The player {player.Name} won with {player.Cash}.");
                                return;
                            }
                        }
                    }
                    else if (currentPlayers == 0)
                    {
                        Console.WriteLine("Nobody won. The house always wins.");
                        return;
                    }
                }
            }
        }
    }
}
