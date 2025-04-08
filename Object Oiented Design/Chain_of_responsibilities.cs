using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public abstract class Handler
    {
        protected Handler nextHandler;

        public void SetNext(Handler handler)
        {
            nextHandler = handler;
        }

        public abstract bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions);
    }

    public class KeyHandlerChain
    {
        private Handler head;

        public KeyHandlerChain(Dungeon dungeon)
        {

            Handler moveUp = new MoveUp();
            Handler current = moveUp;

            current = Add(current, new MoveDown());
            current = Add(current, new MoveLeft());
            current = Add(current, new MoveRight());


            if (dungeon.items.Any() || dungeon.potions.Any())
                current = Add(current, new PickUpItem());

            if (dungeon.items.Any(i => i.Holdable))
            {
                current = Add(current, new EquipItem());
                current = Add(current, new UnequipItem());
            }

            if (dungeon.potions.Any())
                current = Add(current, new Drink_potion());

            current = Add(current, new Throw_inventory());

            Add(current, new TerminatorHandler());

            head = moveUp;
        }
        private Handler Add(Handler current, Handler next)
        {
            current.SetNext(next);
            return next;
        }

        public void HandleInput(Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            head.Handle(key, player, map, items, enemies, potions);
        }
    }


    public class MoveUp : Handler
    {
        
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            
            if (key == ConsoleKey.W)
            {
                player.Move(0, map, enemies);
                player.Notify();
                return true;
            }
                
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);

            }
            return false;
                
        }
    }

    public class MoveLeft : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.A)
            {
                player.Move(1, map, enemies);
                player.Notify();
                return true;
            }
                
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
            }
            return false;
                
        }
    }
    public class MoveDown : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.S)
            {
                player.Move(2, map, enemies);
                player.Notify();
                return true;
            } 
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
                
            }
            return false;
        }
    }

    public class MoveRight : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.D)
            {
                player.Move(3, map, enemies);
                player.Notify();
                return true;
            }
                
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
            }
            return false;
        }
    }


    public class PickUpItem : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.E)
            {
                player.PickUpItem(items, potions);
                return true;
            }
                
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
            }
            return false;
        }
    }

    public class EquipItem : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.I)
            {
                player.Equip_item();
                return true;
            }
                
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
                
            }
            return false;  
        }
    }

    public class UnequipItem : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.U)
            {
                GameStateManager.Instance.WriteLine(42, 1, "Choose a hand to unequip from (0 or 1)");
                ConsoleKey key_2 = Console.ReadKey(true).Key;
                if (key_2 == ConsoleKey.D0)
                {
                    player.Unequip_item(0);
                    return true;
                }
                else if (key_2 == ConsoleKey.D1)
                {
                    player.Unequip_item(1);
                    return true;
                }
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
            }
            return false;
        }
    }
    public class Throw_inventory : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.Z)
            {
                player.Throw_inventory(map, items);
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
            }
            return false;
        }
    }

    public class Drink_potion : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            if (key == ConsoleKey.T)
            {
                player.Drink_potion();
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key, player, map, items, enemies, potions);
            }
            return false;
        }
    }
    public class TerminatorHandler : Handler
    {
        public override bool Handle(ConsoleKey key, Player player, char[,] map, List<Item> items, List<Enemy> enemies, List<Potion> potions)
        {
            
            return false;
        }
    }

}
