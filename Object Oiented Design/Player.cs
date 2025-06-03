using System;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;
using System.Transactions;

namespace Object_Oiented_Design
{
    public enum AttackType { Normal, Magic, Stealth }
    public enum Player_action_enum { Move, Equip, Unequip, Drop, Drink_potion, Attack, Change_stance, Pick_up, Throw_item, Throw_inventory }
    public class Player : ISubject
    {
        public int x { get; set; }
        public int y { get; set; }

        public int Damage {  get; set; }
        public int Defence { get; set; }
        public int Strength { get; set; }
        public int Dexterity { get; set; }
        public int Health { get; set; }
        public int Luck { get; set; }
        public int Aggression { get; set; }
        public int Wisdom { get; set; }
        public int Coins { get; set; }
        public int Gold { get; set; }
        public List<IItem> Inventory { get; private set; }

        public IItem? right_hand;
        public IItem? left_hand;

        public Dictionary<Potion, int> activePotions = new Dictionary<Potion, int>();

        public IVisitor CurrentAttackVisitor { get; set; }
        public Player(int _x, int _y)
        {
            x = _x;
            y = _y;
            Damage = 5; 
            Defence = 10;
            Strength = 10;
            Dexterity = 8;
            Health = 30;
            Luck = 5;
            Aggression = 7;
            Wisdom = 6;
            Coins = 0;
            Gold = 0;
            Inventory = new List<IItem>();
            right_hand = null;
            left_hand = null;
            CurrentAttackVisitor = new NormalAttack(this);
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
                observer.Update(this); 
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
        public void PickUpItem(List<IItem> items, List<Potion> potions)
        {
            IItem? item = items.FirstOrDefault(i => i.x == this.x && i.y == this.y);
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



        public IItem? Select()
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
        public void EquipItemByIndex(int index)
        {
            if (index < 0 || index >= Inventory.Count)
                return;

            var item = Inventory[index];
            Equip_item(item); 
        }
        public void Equip_item(IItem item)
        {
            if (!item.Holdable) return;

            if (item.TwoHanded)
            {
                right_hand = item;
                left_hand = item;
            }
            else
            {
                if (right_hand == null)
                {
                    right_hand = item;
                }
                else if (left_hand == null) left_hand = item;
            }
        }
        //public void Equip_item()
        //{
        //    IItem? item = Select();
        //    if (item == null)
        //    {
        //        return;
        //    }

        //    if (!item.Holdable)
        //    {
        //        return;
        //    }

        //    if (item.TwoHanded)
        //    {
        //        if (right_hand == null && left_hand == null)
        //        {
        //            right_hand = item;
        //            left_hand = item;
        //        }

        //    }
        //    else
        //    {
        //        if (right_hand == null)
        //        {
        //            right_hand = item;
        //        }
        //        else if (left_hand == null)
        //        {
        //            left_hand = item;
        //        }

        //    }
        //}
        public void Unequip_item(int hand) 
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
        public void Throw_item(char[,] map, List<IItem> items)
        {
            IItem? item = Select();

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
        public void Throw_inventory(char[,] map, List<IItem> items)
        {
            if (this.Inventory.Count == 0)
            {
                return;
            }

            List<IItem> thrown_items = this.Inventory.ToList();  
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

        public void Die()
        {
            this.Inventory.Clear();
            Environment.Exit(0);
        }
        public void Attack(Enemy enemy)
        {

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

   
        public void Set_Damage()
        {
            IVisitor visitor;
            int total = 10;

            switch (CurrentAttackVisitor)
            {
                case NormalAttack: visitor = new NormalAttack(this); break;
                case StealthAttack: visitor = new StealthAttack(this); break;
                case MagicAttack: visitor = new MagicAttack(this); break;
                default: visitor = new NormalAttack(this); break;
            }
            visitor = CurrentAttackVisitor;

            var right = right_hand?.Get_visitable();

            if (right_hand != null && right_hand.Get_visitable() != null)
            {
                right.Accept(visitor);
                total+= visitor.GetDamage();
                if (right_hand.TwoHanded)
                {
                    this.Damage = total;
                    return;
                }
            }
            var left = left_hand?.Get_visitable();
            if (left != null)
            {
                left.Accept(visitor);
                total += visitor.GetDamage();
            }

            this.Damage = total;

        }


        public void Set_Defence()
        {
            var visitor = new Defence_Visitor(this);
            int total = 0;
            var right = right_hand?.Get_visitable();
            if (right != null)
            {
                right.Accept(visitor);
                total += visitor.GetDefence();

                if (right_hand.TwoHanded) {
                    this.Defence = total;
                    return;
                }
            }
            var left = left_hand?.Get_visitable();
            if (left != null)
            {
                left.Accept(visitor);
                total += visitor.GetDefence();
            }

            this.Defence = total;
        }

        public void UpdateCombatStats()
        {
            Set_Damage();
            Set_Defence();
        }

    }
}
