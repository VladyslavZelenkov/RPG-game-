using System;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;

namespace Object_Oiented_Design
{
    public class Player : ISubject
    {
        public int x { get; set; }
        public int y { get; set; }


        public int Strength { get; set; }
        public int Dexterity { get; set; }
        public int Health { get; set; }
        public int Luck { get; set; }
        public int Aggression { get; set; }
        public int Wisdom { get; set; }
        public int Coins { get; set; }
        public int Gold { get; set; }
        public List<Item> Inventory { get; private set; }

        public Item? right_hand;
        public Item? left_hand;

        public Dictionary<Potion, int> activePotions = new Dictionary<Potion, int>();

        public Player(int _x, int _y)
        {
            x = _x;
            y = _y;
            Strength = 10;
            Dexterity = 8;
            Health = 20;
            Luck = 5;
            Aggression = 7;
            Wisdom = 6;
            Coins = 0;
            Gold = 0;
            Inventory = new List<Item>();
            right_hand = null;
            left_hand = null;
        }

        public List<IObserver> observers = new List<IObserver>();

        public void Add(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Delete(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in observers.ToList()) 
            {
                observer.Update(); 
            }
            foreach(var potion in activePotions.Keys.ToList())
            {
                activePotions[potion]--;
                if(activePotions[potion] <= 0)
                {
                    activePotions.Remove(potion);
                }

            }

        }
        public void TakeTurn()
        {
            Notify(); 
            
        }

        /// ///////////////////////////////////////////////////////////////// not observer 
        public void Move(int command, char[,] map, List<Enemy> enemies)
        {
            int newX = x;
            int newY = y;

            if (command == 0) // W: Up
            {
                newY = y - 1;
            }
            else if (command == 1) // A: Left
            {
                newX = x - 1;
            }
            else if (command == 2) // S: Down
            {
                newY = y + 1;
            }
            else if (command == 3) // D: Right
            {
                newX = x + 1;
            }

            bool standing_on_enemy = false;
            Enemy? enemy = enemies.FirstOrDefault(it => it.x == newX && it.y == newY);
            if (enemy != null)
            {
                standing_on_enemy = true;
            }

            if (newX >= 0 && newX < map.GetLength(1) && newY >= 0 && newY < map.GetLength(0) && map[newY, newX] != '█' && !standing_on_enemy)
            {
                x = newX;
                y = newY;
            }
        }
        public void PickUpItem(List<Item> items, List<Potion> potions)
        {
            Item? item = items.FirstOrDefault(i => i.x == this.x && i.y == this.y);
            Potion? potion = potions.FirstOrDefault(i => i.x == this.x && i.y == this.y);
            if (item != null)
            {
                this.Inventory.Add(item);
                if (item.Name == "Coin")
                    this.Coins += 1;
                else if (item.Name == "Gold")
                    this.Gold += 1;
                items.Remove(item);
            }
            if (potion != null)
            {
                this.Inventory.Add(potion);
                potions.Remove(potion);
            }
        }



        public Item? Select()
        {
            if (this.Inventory.Count == 0)
            {
                Console.ReadKey();
                return null;
            }

            int index = 0;
            int menuX = 42;
            int menuY = 2;

            while (true)
            {
                for (int i = 0; i < this.Inventory.Count + 2; i++)
                {
                    Console.SetCursorPosition(menuX, menuY + i);
                    Console.Write(new string(' ', 30));
                }

                GameStateManager.Instance.WriteLine(menuX, menuY, "Inventory:");
                for (int i = 0; i < this.Inventory.Count; i++)
                {
                    Console.SetCursorPosition(menuX, menuY + i + 1);
                    if (i == index)
                    {

                        GameStateManager.Instance.WriteLine(menuX, menuY + i + 1, $"> {this.Inventory[i].Name}");
                    }

                    else
                    {
                        GameStateManager.Instance.WriteLine(menuX, menuY + i + 1, $"  {this.Inventory[i].Name}");

                    }

                }

                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.DownArrow:
                        if (index == this.Inventory.Count - 1)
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
                            index = this.Inventory.Count - 1;
                            break;
                        }
                        else
                        {
                            index--;
                            break;
                        }

                    case ConsoleKey.Enter:
                        return this.Inventory[index];

                    case ConsoleKey.Escape:
                        return null;
                }
            }
        }

        public void Equip_item()
        {
            Item? item = Select();
            if (item == null)
            {
                return;
            }

            if (!item.Holdable)
            {
                return;
            }

            if (item.TwoHanded)
            {
                if (right_hand == null && left_hand == null)
                {
                    right_hand = item;
                    left_hand = item;
                }

            }
            else
            {
                if (right_hand == null)
                {
                    right_hand = item;
                }
                else if (left_hand == null)
                {
                    left_hand = item;
                }

            }
        }
        public void Unequip_item(int hand) // 0 - for right, 1 - for left
        {
            if (hand == 0 && right_hand != null)
            {
                if (right_hand.TwoHanded)
                {
                    left_hand = null;
                }
                right_hand = null;
            }
            else if (hand == 1 && left_hand != null)
            {
                if (left_hand.TwoHanded)
                {
                    right_hand = null;
                }
                left_hand = null;
            }
        }
        public void Throw_item(char[,] map, List<Item> items)
        {
            Item? item = Select();

            if (item == null)
            {
                return;
            }
            if (right_hand == item)
            {

                right_hand = null;
            }
            if (left_hand == item)
            {

                left_hand = null;
            }
            Inventory.Remove(item);
            int X = x;
            int Y = y;

            Console.SetCursorPosition(Game.width + 2, Inventory.Count + 5);
            GameStateManager.Instance.WriteLine(Game.width + 2, Inventory.Count + 5, "Choose the direction (W/A/S/D)");
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.W:
                    Y--;
                    break;
                case ConsoleKey.A:
                    X--;
                    break;
                case ConsoleKey.S:
                    Y++;
                    break;
                case ConsoleKey.D:
                    X++;
                    break;
            }
            if (X < 0 || X >= map.GetLength(1) || Y < 0 || Y >= map.GetLength(0) || map[Y, X] == '█')
            {
                X = x;
                Y = y;
            }
            item.x = X; item.y = Y;
            items.Add(item);
        }
        public void Throw_inventory(char[,] map, List<Item> items)
        {
            if (this.Inventory.Count == 0)
            {
                return;
            }

            List<Item> thrown_items = this.Inventory.ToList();  
            this.Inventory.Clear();
            if (right_hand != null)
            {

                right_hand = null;
            }
            if (left_hand != null)
            {

                left_hand = null;
            }

            int x = this.x;
            int y = this.y;

            GameStateManager.Instance.WriteLine(Game.width + 2, Inventory.Count + 5, "Choose the direction (W/A/S/D)");
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.W: y--; break;
                case ConsoleKey.A: x--; break;
                case ConsoleKey.S: y++; break;
                case ConsoleKey.D: x++; break;
            }

           
            if (x >= 0 && x < map.GetLength(1) && y >= 0 && y < map.GetLength(0) && map[y, x] != '█')
            {
                foreach (Item item in thrown_items)
                {
                    item.x = x;
                    item.y = y;
                    items.Add(item);  
                }
            }
        }


        public void Drink_potion()
        {
            Potion? potion = null;
            if(right_hand != null && right_hand is Potion)
            {
                potion = (Potion)right_hand;
                potion.Use(this);
                right_hand = null;
                Inventory.Remove(potion);
                activePotions[potion] = potion.effect.Get_duration();
            }
            else if (left_hand != null && left_hand is Potion)
            {
                potion = (Potion)left_hand;
                potion.Use(this);
                left_hand = null;
                Inventory.Remove(potion);
                activePotions[potion] = potion.effect.Get_duration();
            }

        }


    }
}
