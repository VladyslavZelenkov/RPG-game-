using System;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;

class Program
{
    static void Main()
    {
        Game game = new Game();
        game.Start();
    }
}

public interface IItem
{
    int x { get; }
    int y { get; }
    string Name { get; }
    char Symbol { get; }
    int Damage { get; }
    bool Holdable { get; }
    bool TwoHanded { get; }

}
class Item : IItem
{
    public int x { get; set; }
    public int y { get; set; }
    public char Symbol { get; set; }
    public string Name { get; set; }
    public int Damage { get; set; }
    public bool Holdable { get; set; }
    public bool TwoHanded { get; set; }

    public Item(int _x, int _y, string name, char symbol, bool holdable, bool twoHanded = false, int damage = 0)
    {
        Holdable = holdable;
        x= _x;
        y= _y;
        Name = name;
        Symbol = symbol;
        Damage = damage;
        TwoHanded = twoHanded;
    }
}


public abstract class ItemDecorator : IItem
{
    protected IItem _Item;

    public virtual char Symbol => _Item.Symbol;
    public virtual int x => _Item.x;
    public virtual int y => _Item.y;

    public virtual string Name => _Item.Name;
    public virtual int Damage => _Item.Damage;

    public virtual bool Holdable => _Item.Holdable;
    public virtual bool TwoHanded => _Item.TwoHanded;
    public ItemDecorator(IItem item)
    {
        _Item = item;
    }
}

public class UnluckyDecorator : ItemDecorator
{
    public UnluckyDecorator(IItem item) : base(item) { }
    public override string Name => _Item.Name + "(Unlucky)";
    public override int Damage => _Item.Damage - 5;

}

public class PowerfulDecorator : ItemDecorator
{
    public PowerfulDecorator(IItem item) : base(item) { }
    public override string Name => _Item.Name + "(Powerful)";
    public override int Damage => _Item.Damage + 5;
}
public class CursedDecorator : ItemDecorator
{
    public CursedDecorator(IItem item) : base(item) { }
    public override string Name => _Item.Name + " (Cursed)";
    public override int Damage => _Item.Damage - 10;
}
public class LightDecorator : ItemDecorator
{
    public LightDecorator(IItem item) : base(item) { }
    public override string Name => _Item.Name + " (Light)";
    public override bool TwoHanded => false;
}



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

    public void Move(int command, char[,] map)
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

        if (newX >= 0 && newX < map.GetLength(1) && newY >= 0 && newY < map.GetLength(0) && map[newY, newX] != '█')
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
        int menuX = 50;
        int menuY = 2;

        while (true)
        {
            for (int i = 0; i < this.Inventory.Count + 2; i++)
            {
                Console.SetCursorPosition(menuX, menuY + i);
                Console.Write(new string(' ', 30));
            }

            Console.SetCursorPosition(menuX, menuY);
            Console.WriteLine("Inventory:");

            for (int i = 0; i < this.Inventory.Count; i++)
            {
                Console.SetCursorPosition(menuX, menuY + i + 1);
                if (i == index)
                    Console.Write($"> {this.Inventory[i].Name}");
                else
                    Console.Write($"  {this.Inventory[i].Name}");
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

        Console.SetCursorPosition(Game.width + 10, Inventory.Count + 5);
        Console.WriteLine("Choose the direction (W/A/S/D)");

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

class Game
    {
        public const int height = 20;
        public const int width = 40;
        public Player player;
        public char[,] map = new char[height, width];

        public List<Item> items = new List<Item>();
        public Game()
        {
        player = new Player(1, 1);
        }
        public void Start()
        {

            InitializeMap();
            while (true)
            {
                Console.Clear();
                Map();
                Stats();
                Obtain_Movement();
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
        if(assess_y > 1)
        {
            walls.Add((assess_x, assess_y-1));
        }
        if(assess_x < width - 2)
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


    public void Map()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (player.x == x && player.y == y)
                    {
                        Console.Write('#');
                    }
                    else
                    {
                        Item? item = items.FirstOrDefault(it => it.x == x && it.y == y);
                        if (item != null)
                            Console.Write(item.Symbol);
                        else
                            Console.Write(map[y, x]);
                    }
                }
                Console.WriteLine();
            }
        }

        public void Stats()
        {
            int handsX = 0;  
            int handsY = 0;
            Console.WriteLine("Player Stats:");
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

            int handX = handsX + 42;  
            int handY = handsY + 20;

            Console.SetCursorPosition(handX, handY);
            Console.WriteLine($"Right Hand: {(player.right_hand != null ? player.right_hand.Name : "Empty")}");

            Console.SetCursorPosition(handX, handY + 1);
            Console.WriteLine($"Left Hand: {(player.left_hand != null ? player.left_hand.Name : "Empty")}");

        
        Item? item = items.FirstOrDefault(i => i.x == player.x && i.y == player.y);
        if (item != null)
        {
            Console.SetCursorPosition(42, 25);
            Console.WriteLine($"Standing on: {item.Name}");
        }
        else
        {
            Console.SetCursorPosition(42, 25);
            Console.WriteLine("Standing on: Nothing");
        }
        }

        public void Obtain_Movement()
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.W: player.Move(0, map); break; // Up
                case ConsoleKey.A: player.Move(1, map); break; // Left
                case ConsoleKey.S: player.Move(2, map); break; // Down
                case ConsoleKey.D: player.Move(3, map); break; // Right
                case ConsoleKey.E: PickUpItem(); break;
                case ConsoleKey.I: player.Equip_item(); break;
                case ConsoleKey.Q: player.Throw_item(map, items); break;
                case ConsoleKey.U:
                {
                    Console.SetCursorPosition(42, 1);
                    Console.WriteLine("Choose a hand to unequip from (0 or 1)");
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
