using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    class GameStateManager
    {
        private static GameStateManager _instance;
        private GameStateManager() { }
        public static GameStateManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameStateManager();
                }
                return _instance;
            }
        }
 
        public void Map(char[,] map, Player player, List<IItem> items, List<Enemy> enemies, List<Potion> potions)
        {
            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    if (player.x == x && player.y == y)
                    {
                        Console.Write('#');
                    }
                    else
                    {
                        IItem? item = items.FirstOrDefault(it => it.x == x && it.y == y);
                        Enemy? enemy = enemies.FirstOrDefault(it => it.x == x && it.y == y);
                        Potion? potion = potions.FirstOrDefault(it => it.x == x && it.y == y);
                        if (item != null)
                        {
                            Console.Write(item.Symbol);
                        }  
                        else if (enemy != null)
                        {
                            Console.Write(enemy.Symbol);
                        }
                        else if (potion != null)
                        {
                            Console.Write(potion.Symbol);
                        }
                        else
                        {
                            Console.Write(map[y, x]);
                        }
                            
                        
                        
                        
                    }
                }
                Console.WriteLine();
            }
        }

        public void WriteLine(int x, int y, string text)
        {
            Console.SetCursorPosition(x, y);
            Console.WriteLine(text);
        }

        public void UpdatePotionEffects(Dictionary<Potion, int> activePotions)
        {
            int y = 2;
            WriteLine(75, y, "🧪 Active Potion Effects:");

            foreach (var entry in activePotions)
            {
                y++;
                WriteLine(75, y, $"{entry.Key.Name}: {entry.Value} turns left");
            }
        }
        public void Stats(Player player, List<IItem> items, List<Potion> potions)
        {
            int X = 0;
            int Y = 20;
            Console.SetCursorPosition(X, Y);
            Console.WriteLine("Player Stats:");
            //Console.WriteLine($"Damage: {player.Damage}");
            //Console.WriteLine($"Defence: {player.Defence}");
            Console.WriteLine($"Strength: {player.Strength}");
            Console.WriteLine($"Dexterity: {player.Dexterity}");
            Console.WriteLine($"Health: {player.Health}");
            Console.WriteLine($"Luck: {player.Luck}");
            Console.WriteLine($"Aggression: {player.Aggression}");
            Console.WriteLine($"Wisdom: {player.Wisdom}");
            Console.WriteLine($"Coins: {player.Coins}");
            Console.WriteLine($"Gold: {player.Gold}");
            Console.Write("Inventory: ");
            if (player.Inventory.Count == 0)
            {
                Console.Write("Empty");
            }
            else
            {
                for (int i = 0; i < player.Inventory.Count; i++)
                {
                    Console.Write(player.Inventory[i].Name);
                    if (i < player.Inventory.Count - 1)
                    {
                        Console.Write(", ");
                    }
                }
            }

            int handX = 42;
            int handY = 20;

            Console.SetCursorPosition(handX, handY);
            Console.WriteLine($"Right Hand: {(player.right_hand != null ? player.right_hand.Name : "Empty")}");

            Console.SetCursorPosition(handX, handY + 1);
            Console.WriteLine($"Left Hand: {(player.left_hand != null ? player.left_hand.Name : "Empty")}");


            IItem? item = items.FirstOrDefault(i => i.x == player.x && i.y == player.y);
            Potion? potion = potions.FirstOrDefault(i => i.x == player.x && i.y == player.y);
            if (item != null)
            {
                Console.SetCursorPosition(42, 25);
                Console.WriteLine($"Standing on: {item.Name}");
            }
            else if(potion != null)
            {
                Console.SetCursorPosition(42, 25);
                Console.WriteLine($"Standing on: {potion.Name}");
            }
            else
            {
                Console.SetCursorPosition(42, 25);
                Console.WriteLine("Standing on: Nothing");
            }
            this.WriteLine(X + 15, Y + 1, $"Damage: {player.Damage}");
            this.WriteLine(X + 15, Y + 2, $"Defence: {player.Defence}");
            
            string Attack_stats = string.Empty;
            if (player.CurrentAttackVisitor is NormalAttack)
            {
                Attack_stats = "Normal";
            }
            else if (player.CurrentAttackVisitor is StealthAttack)
            {
                Attack_stats = "Stealth";
            }
            else if(player.CurrentAttackVisitor is MagicAttack)
            {
                Attack_stats = "Magic";
            }
            this.WriteLine(handX, handY + 2, $"Stance: {Attack_stats}");
        }
        public void Not_valid_action(ConsoleKey key)
        {
            WriteLine(42, 27, $"'{key}' is not a valid action key.");
        }

        public void ShowInstructions(List<string> instructions)
        {
            int x = 42;
            int y = 12;
            Console.SetCursorPosition(x, y);
            for(int i = 0; i<instructions.Count; i++)
            {
                Console.WriteLine(instructions[i].ToString());
                Console.SetCursorPosition(x, y+i);
            }
           
        }


        public IItem? Select(Player player)
        {
            if (player.Inventory.Count == 0)
            {
                Console.ReadKey();
                return null;
            }

            int index = 0;
            int menuX = 42;
            int menuY = 2;

            while (true)
            {
                for (int i = 0; i < player.Inventory.Count + 2; i++)
                {
                    Console.SetCursorPosition(menuX, menuY + i);
                    Console.Write(new string(' ', 30));
                }

                Console.SetCursorPosition(menuX, menuY);
                Console.WriteLine("Inventory:");

                for (int i = 0; i < player.Inventory.Count; i++)
                {
                    Console.SetCursorPosition(menuX, menuY + i + 1);
                    if (i == index)
                        Console.Write($"> {player.Inventory[i].Name}");
                    else
                        Console.Write($"  {player.Inventory[i].Name}");
                }

                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.DownArrow:
                        if (index == player.Inventory.Count - 1)
                        {
                            index = 0;
                            break;
                        }
                        else
                        {
                            index++;
                            break;
                        }

                    case ConsoleKey.UpArrow:

                        if (index == 0)
                        {
                            index = player.Inventory.Count - 1;
                            break;
                        }
                        else
                        {
                            index--;
                            break;
                        }

                    case ConsoleKey.Enter:
                        return player.Inventory[index];

                    case ConsoleKey.Escape:
                        return null;
                }
            }
        }



    }
}
