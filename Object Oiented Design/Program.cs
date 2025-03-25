using System;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;
using System.Timers;

namespace Object_Oiented_Design
{
    class Program
    {
        static void Main()
        {
            Game game = new Game();
            game.Start();
        }
    }

    
    class Game
    {
        public const int height = 20;
        public const int width = 40;
        public Player player;
        public char[,] map = new char[height, width];

        public List<Item> items = new List<Item>();
        public List<Enemy> enemies = new List<Enemy>();
        public List<Potion> potions = new List<Potion>();
        public static List<string> instructions;
        public Game()
        {
            player = new Player(1, 1);
        }

        public static Dungeon dungeon;
        public static System.Timers.Timer enemyTimer;
        public static bool enemyMoved = false;
        
        public void Start()
        {
            //GameStateManager.Instance.Initialize(player, map, items, height, width);
            //DungeonBuilder dungeonBuilder = new DungeonBuilder();
            //InitializeMap();

            dungeon = DungeonBuilder.BuildEmptyDungeon()
                    .SetSize(40, 20)
                    .BuildFilledDungeon()
                    .Maze()
                    .Chambers(3)
                    .ConnectRooms()
                    .AddItems()
                    .AddPotions()
                    .AddEnemies()
                    .Build();
            
            map = dungeon.map;
            items = dungeon.items;
            enemies = dungeon.enemies;
            potions = dungeon.potions;

            instructions = InstructionsBuilder.Build_empty_instructions()
                .Move()
                .Items_to_pick(items)
                .Items_eqipable(items)
                .Warnings(enemies)
                .Build();

            while (true)
            {
                Console.Clear();
                GameStateManager.Instance.Map(map, player, items, enemies, potions);
                GameStateManager.Instance.Stats(player, items, potions);
                GameStateManager.Instance.ShowInstructions(instructions);
                Obtain_Action();
            }

        }


        public void InitializeMap()
        {
            Random rand = new Random();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    map[y, x] = '█';
                }
            }

            List<(int x, int y)> walls = new List<(int x, int y)>();

            int startX = 1;
            int startY = 1;
            map[startY, startX] = ' ';

            AddWalls(startX, startY, walls);

            while (walls.Count > 0)
            {

                int index = rand.Next(walls.Count);

                int assess_x = walls[index].x;
                int assess_y = walls[index].y;
                walls.RemoveAt(index);

                if (IsWallValid(assess_x, assess_y))
                {

                    map[assess_y, assess_x] = ' ';

                    AddWalls(assess_x, assess_y, walls);
                }
            }
            List<Item> possible_items_with_modifiers = new List<Item>
        {

            new Item(0, 0, "Basic Sword", '/', true, false, 10),
            new Item(0, 0, "Strong Sword", '!', true, false, 15),
            new Item(0, 0, "Legendary Sword", '*', true, true, 25)
        };
            List<Item> possible_items_without_modifiers = new List<Item>
        {
            new Item(0, 0, "Coin", '$', false),
            new Item(0, 0, "Gold", '&', false),
        };
            List<Func<IItem, IItem>> decorators = new List<Func<IItem, IItem>>
        {
            item => new PowerfulDecorator(item),
            item => new UnluckyDecorator(item),
            item => new CursedDecorator(item),
            item => new LightDecorator(item),
        };


            int item_quantity_without_modificators = 4;
            for (int i = 0; i < item_quantity_without_modificators; i++)
            {
                int x, y;
                do
                {
                    x = rand.Next(1, width - 1);
                    y = rand.Next(1, height - 1);
                }
                while (map[y, x] != ' ');

                Item selectedItem = possible_items_without_modifiers[rand.Next(possible_items_without_modifiers.Count)];
                items.Add(new Item(x, y, selectedItem.Name, selectedItem.Symbol, selectedItem.Holdable, selectedItem.TwoHanded, selectedItem.Damage));
            }


            int item_quantity_with_modificators = 3;
            for (int i = 0; i < item_quantity_with_modificators; i++)
            {
                int x, y;
                do
                {
                    x = rand.Next(1, width - 1);
                    y = rand.Next(1, height - 1);
                }
                while (map[y, x] != ' ');

                Item selectedItem = possible_items_with_modifiers[rand.Next(possible_items_with_modifiers.Count)];
                IItem finalItem = selectedItem;
                int decorators_quantity = rand.Next(3);

                for (int d = 0; d < decorators_quantity; d++)
                {
                    finalItem = decorators[rand.Next(decorators.Count)](finalItem);
                }
                items.Add(new Item(x, y, finalItem.Name, finalItem.Symbol, finalItem.Holdable, finalItem.TwoHanded, finalItem.Damage));
            }

        }

        public void AddWalls(int assess_x, int assess_y, List<(int x, int y)> walls)
        {
            if (assess_x > 1)
            {
                walls.Add((assess_x - 1, assess_y));
            }
            if (assess_y > 1)
            {
                walls.Add((assess_x, assess_y - 1));
            }
            if (assess_x < width - 2)
            {
                walls.Add((assess_x + 1, assess_y));
            }
            if (assess_y < height - 2)
            {
                walls.Add((assess_x, assess_y + 1));
            }
        }


        public bool IsWallValid(int assess_x, int assess_y)
        {
            int neighbours = 0;

            if (assess_x < width - 1 && map[assess_y, assess_x + 1] == ' ')
            {
                neighbours++;
            }
            if (assess_y < height - 1 && map[assess_y + 1, assess_x] == ' ')
            {
                neighbours++;
            }
            if (assess_x > 0 && map[assess_y, assess_x - 1] == ' ')
            {
                neighbours++;
            }
            if (assess_y > 0 && map[assess_y - 1, assess_x] == ' ')
            {
                neighbours++;
            }



            if (neighbours > 1)
            {
                return false;
            }
            if (assess_x == 0 || assess_x == width || assess_y == 0 || assess_y == height)
            {
                return false;
            }
            return true;
        }


        //public void Map()
        //{
        //    for (int y = 0; y < height; y++)
        //    {
        //        for (int x = 0; x < width; x++)
        //        {
        //            if (player.x == x && player.y == y)
        //            {
        //                Console.Write('#');
        //            }
        //            else
        //            {
        //                Item? item = items.FirstOrDefault(it => it.x == x && it.y == y);
        //                if (item != null)
        //                    Console.Write(item.Symbol);
        //                else
        //                    Console.Write(map[y, x]);
        //            }
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //public void Stats()
        //{
        //    int handsX = 0;
        //    int handsY = 0;
        //    Console.WriteLine("Player Stats:");
        //    Console.WriteLine($"Strength: {player.Strength}");
        //    Console.WriteLine($"Dexterity: {player.Dexterity}");
        //    Console.WriteLine($"Health: {player.Health}");
        //    Console.WriteLine($"Luck: {player.Luck}");
        //    Console.WriteLine($"Aggression: {player.Aggression}");
        //    Console.WriteLine($"Wisdom: {player.Wisdom}");
        //    Console.WriteLine($"Coins: {player.Coins}");
        //    Console.WriteLine($"Gold: {player.Gold}");
        //    Console.Write("Inventory: ");
        //    if (player.Inventory.Count == 0)
        //    {
        //        Console.Write("Empty");
        //    }
        //    else
        //    {
        //        for (int i = 0; i < player.Inventory.Count; i++)
        //        {
        //            Console.Write(player.Inventory[i].Name);
        //            if (i < player.Inventory.Count - 1)
        //            {
        //                Console.Write(", ");
        //            }
        //        }
        //    }

        //    int handX = handsX + 42;
        //    int handY = handsY + 20;

        //    Console.SetCursorPosition(handX, handY);
        //    Console.WriteLine($"Right Hand: {(player.right_hand != null ? player.right_hand.Name : "Empty")}");

        //    Console.SetCursorPosition(handX, handY + 1);
        //    Console.WriteLine($"Left Hand: {(player.left_hand != null ? player.left_hand.Name : "Empty")}");


        //    Item? item = items.FirstOrDefault(i => i.x == player.x && i.y == player.y);
        //    if (item != null)
        //    {
        //        Console.SetCursorPosition(42, 25);
        //        Console.WriteLine($"Standing on: {item.Name}");
        //    }
        //    else
        //    {
        //        Console.SetCursorPosition(42, 25);
        //        Console.WriteLine("Standing on: Nothing");
        //    }
        //}



        public void Obtain_Action()
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.W: player.Move(0, map, enemies); break; // Up
                case ConsoleKey.A: player.Move(1, map, enemies); break; // Left
                case ConsoleKey.S: player.Move(2, map, enemies); break; // Down
                case ConsoleKey.D: player.Move(3, map, enemies); break; // Right
                case ConsoleKey.E: PickUpItem(); break;
                case ConsoleKey.I: player.Equip_item(); break;
                case ConsoleKey.Q: player.Throw_item(map, items); break;
                case ConsoleKey.U:
                    {
                        Console.SetCursorPosition(42, 1);
                        //Console.WriteLine("Choose a hand to unequip from (0 or 1)");
                        GameStateManager.Instance.WriteLine(42, 1, "Choose a hand to unequip from (0 or 1)");
                        ConsoleKey key_2 = Console.ReadKey(true).Key;
                        switch (key_2)
                        {
                            case ConsoleKey.D0: player.Unequip_item(0); break;
                            case ConsoleKey.D1: player.Unequip_item(1); break;
                            case 0: break;
                        }
                        break;

                    }

            }
        }


        public void PickUpItem()
        {
            Item? item = items.FirstOrDefault(i => i.x == player.x && i.y == player.y);
            if (item != null)
            {
                player.Inventory.Add(item);
                if (item.Name == "Coin")
                    player.Coins += 1;
                else if (item.Name == "Gold")
                    player.Gold += 1;
                items.Remove(item);
            }
        }
    }
}
