using System;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;

namespace Object_Oiented_Design
{
    class Player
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

            //Console.SetCursorPosition(menuX, menuY);
            //Console.WriteLine("Inventory:");
            GameStateManager.Instance.WriteLine(menuX, menuY, "Inventory:");
            for (int i = 0; i < this.Inventory.Count; i++)
            {
                Console.SetCursorPosition(menuX, menuY + i + 1);
                if (i == index)
                {
                    //Console.Write($"> {this.Inventory[i].Name}");
                    GameStateManager.Instance.WriteLine(menuX, menuY + i + 1, $"> {this.Inventory[i].Name}");
                }
                    
                else
                {
                        GameStateManager.Instance.WriteLine(menuX, menuY + i + 1, $"  {this.Inventory[i].Name}");
                        //Console.Write($"  {this.Inventory[i].Name}");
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
        //Item? item = GameStateManager.Instance.Select(this);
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
            //Item? item = Select();
        Item? item = GameStateManager.Instance.Select(this);
        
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
        //Console.WriteLine("Choose the direction (W/A/S/D)");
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
}
}
