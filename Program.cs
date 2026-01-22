using System;
using System.Collections.Generic;

namespace DragonSlayer
{
    class Program
    {
        static int playerHealth = 100;
        static int playerMaxHealth = 100;
        static int dragonHealth = 150;
        static int playerAttackPower = 15;
        static int potionCount = 3;
        static int turnNumber = 0;
        static Random random = new Random();
        static List<string> battleLog = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║     DRAGON SLAYER - THE GAME         ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            Console.Write("Enter your hero's name: ");
            string playerName = GetValidTextInput();

            Console.WriteLine($"\nWelcome, brave {playerName}!");
            Console.WriteLine($"A fearsome dragon threatens the kingdom!");
            Console.WriteLine();

            Console.Write("Choose your difficulty (1-Normal, 2-Hard, 3-Impossible): ");
            int difficulty = GetValidNumberInput(1, 3);

            dragonHealth = 100 + (difficulty * 50);
            playerAttackPower = 20 - (difficulty * 3);

            Console.WriteLine($"\nDifficulty set to: {GetDifficultyName(difficulty)}");
            Console.WriteLine($"Dragon Health: {dragonHealth} | Your Attack Power: {playerAttackPower}");
            Console.WriteLine("\nPrepare for battle!\n");
            System.Threading.Thread.Sleep(1500);

            while (playerHealth > 0 && dragonHealth > 0)
            {
                turnNumber++;
                Console.WriteLine($"\n═══ TURN {turnNumber} ═══");

                DisplayGameStatus(playerName);

                Console.WriteLine("\nWhat will you do?");
                Console.WriteLine("1. Attack");
                Console.WriteLine("2. Heavy Attack (risky)");
                Console.WriteLine("3. Use Potion");
                Console.WriteLine("4. Defend");
                Console.Write("\nYour choice: ");

                int choice = GetValidNumberInput(1, 4);

                if (choice == 1)
                {
                    PerformAttack(playerName, false);
                }
                else if (choice == 2)
                {
                    PerformHeavyAttack(playerName);
                }
                else if (choice == 3)
                {
                    UsePotion(playerName);
                }
                else if (choice == 4)
                {
                    DefendTurn(playerName);
                }

                if (dragonHealth <= 0)
                {
                    break;
                }

                Console.WriteLine("\n--- Dragon's Turn ---");
                System.Threading.Thread.Sleep(1000);
                DragonAttack(playerName);

                if (playerHealth <= 0)
                {
                    break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }

            DisplayGameResult(playerName);
            DisplayBattleLog();
        }

        static string GetValidTextInput()
        {
            string input;
            while (true)
            {
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Trim().Length == 0)
                {
                    Console.Write("Invalid input! Please enter a valid name: ");
                    continue;
                }
                break;
            }
            return input.Trim();
        }

        static int GetValidNumberInput(int min, int max)
        {
            int number;
            while (true)
            {
                string input = Console.ReadLine();

                if (!int.TryParse(input, out number))
                {
                    Console.Write($"Invalid input! Please enter a number between {min} and {max}: ");
                    continue;
                }

                if (number < min || number > max)
                {
                    Console.Write($"Number out of range! Enter a number between {min} and {max}: ");
                    continue;
                }
                break;
            }
            return number;
        }

        static void DisplayGameStatus(string playerName)
        {
            Console.WriteLine($"\n{playerName}'s Health: {playerHealth}/{playerMaxHealth} HP");
            Console.WriteLine($"Dragon's Health: {dragonHealth} HP");
            Console.WriteLine($"Potions Remaining: {potionCount}");
        }

        static void PerformAttack(string playerName, bool isHeavy)
        {
            int baseDamage = isHeavy ? playerAttackPower + 10 : playerAttackPower;
            int damageVariation = random.Next(-3, 6);
            int totalDamage = baseDamage + damageVariation;

            bool isCritical = random.Next(1, 101) <= 20;

            if (isCritical && !isHeavy)
            {
                totalDamage = (int)(totalDamage * 1.5);
                Console.WriteLine($"🔥 CRITICAL HIT! 🔥");
            }

            dragonHealth -= totalDamage;

            string attackType = isHeavy ? "heavy attack" : "attack";
            Console.WriteLine($"{playerName} performs a {attackType} for {totalDamage} damage!");

            battleLog.Add($"Turn {turnNumber}: {playerName} dealt {totalDamage} damage");
        }

        static void PerformHeavyAttack(string playerName)
        {
            Console.WriteLine($"{playerName} prepares a HEAVY ATTACK!");

            int hitChance = random.Next(1, 101);

            if (hitChance <= 70)
            {
                PerformAttack(playerName, true);
            }
            else
            {
                Console.WriteLine($"{playerName}'s heavy attack MISSED!");
                battleLog.Add($"Turn {turnNumber}: {playerName} missed heavy attack");
            }
        }

        static void UsePotion(string playerName)
        {
            if (potionCount > 0 && playerHealth < playerMaxHealth)
            {
                int healAmount = 50;
                playerHealth += healAmount;

                if (playerHealth > playerMaxHealth)
                {
                    playerHealth = playerMaxHealth;
                }

                potionCount--;
                Console.WriteLine($"{playerName} drinks a potion and restores {healAmount} HP!");
                battleLog.Add($"Turn {turnNumber}: {playerName} used a potion");
            }
            else if (potionCount <= 0)
            {
                Console.WriteLine("No potions left!");
                battleLog.Add($"Turn {turnNumber}: {playerName} tried to use potion (none left)");
            }
            else
            {
                Console.WriteLine("Your health is already full!");
            }
        }

        static void DefendTurn(string playerName)
        {
            Console.WriteLine($"{playerName} takes a defensive stance!");
            Console.WriteLine("Incoming damage will be reduced this turn.");
            battleLog.Add($"Turn {turnNumber}: {playerName} defended");
        }

        static void DragonAttack(string playerName)
        {
            int dragonBaseDamage = 12;
            int damageVariation = random.Next(-2, 5);
            int dragonDamage = dragonBaseDamage + damageVariation;

            int specialAttackChance = random.Next(1, 101);

            if (specialAttackChance <= 25)
            {
                dragonDamage = (int)(dragonDamage * 1.8);
                Console.WriteLine("🔥 The Dragon uses FIRE BREATH! 🔥");
            }

            playerHealth -= dragonDamage;
            Console.WriteLine($"The Dragon attacks {playerName} for {dragonDamage} damage!");

            battleLog.Add($"Turn {turnNumber}: Dragon dealt {dragonDamage} damage to {playerName}");
        }

        static void DisplayGameResult(string playerName)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║            BATTLE ENDED              ║");
            Console.WriteLine("╚══════════════════════════════════════╝\n");

            if (playerHealth > 0 && dragonHealth <= 0)
            {
                Console.WriteLine($"🎉 VICTORY! 🎉");
                Console.WriteLine($"{playerName} has slain the dragon!");
                Console.WriteLine($"You survived with {playerHealth} HP remaining.");
                Console.WriteLine($"The kingdom is saved!");
            }
            else if (playerHealth <= 0 && dragonHealth > 0)
            {
                Console.WriteLine($"💀 DEFEAT 💀");
                Console.WriteLine($"{playerName} has fallen in battle...");
                Console.WriteLine($"The dragon had {dragonHealth} HP remaining.");
                Console.WriteLine($"The kingdom falls into darkness...");
            }
            else
            {
                Console.WriteLine($"⚔️ SACRIFICE ⚔️");
                Console.WriteLine($"Both {playerName} and the dragon have fallen!");
                Console.WriteLine($"{playerName} has sacrificed themselves to save the kingdom...");
            }

            Console.WriteLine($"\nBattle lasted {turnNumber} turns.");
        }

        static void DisplayBattleLog()
        {
            Console.WriteLine("\n--- Battle Log ---");

            foreach (string logEntry in battleLog)
            {
                Console.WriteLine(logEntry);
            }
        }

        static string GetDifficultyName(int difficulty)
        {
            if (difficulty == 1)
            {
                return "Normal";
            }
            else if (difficulty == 2)
            {
                return "Hard";
            }
            else
            {
                return "Impossible";
            }
        }
    }
}
