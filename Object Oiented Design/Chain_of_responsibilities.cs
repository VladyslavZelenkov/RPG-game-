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

        public abstract bool Handle(KeyInputMessage key_message, Game_2 game);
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
                current = Add(current, new NormalAttackHandler());
                current = Add(current, new StealthAttackHandler());
                current = Add(current, new MagicAttackHandler());
            }

            if (dungeon.potions.Any())
                current = Add(current, new Drink_potion());

            current = Add(current, new Throw_inventory());
            current = Add(current, new Attack());
            

            Add(current, new TerminatorHandler());

            head = moveUp;
        }
        private Handler Add(Handler current, Handler next)
        {
            current.SetNext(next);
            return next;
        }

        public void HandleInput(KeyInputMessage key_message, Game_2 game)
        {
            head.Handle(key_message, game);
        }
    }


    public class MoveUp : Handler
    {
        
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            
            if (key_message.Key == "W")
            {

                game.players[key_message.ClientId].Move(0, game.map, game.enemies);
                game.players[key_message.ClientId].Notify();
                return true;
            }
                
            else if (nextHandler != null)
            {

                return nextHandler.Handle(key_message, game);

            }


            return false;
                
        }
    }

    public class MoveLeft : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {

            if (key_message.Key == "A")
            {
                game.players[key_message.ClientId].Move(1, game.map, game.enemies);
                game.players[key_message.ClientId].Notify();
                return true;
            }

            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);

            }
            return false;

        }
    }
    public class MoveDown : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {

            if (key_message.Key == "S")
            {

                game.players[key_message.ClientId].Move(2, game.map, game.enemies);
                game.players[key_message.ClientId].Notify();
                return true;
            }

            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);

            }
            return false;

        }
    }

    public class MoveRight : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {

            if (key_message.Key == "D")
            {
                game.players[key_message.ClientId].Move(3, game.map, game.enemies);
                game.players[key_message.ClientId].Notify();
                return true;
            }

            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);

            }
            return false;

        }
    }


    public class PickUpItem : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "E")
            {
                game.players[key_message.ClientId].PickUpItem(game.items, game.potions);
                return true;
            }
                
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }

    public class EquipItem : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "I")
            {

                if (key_message.ItemIndex.HasValue && key_message.ItemIndex.Value >= 0 && key_message.ItemIndex.Value < game.players[key_message.ClientId].Inventory.Count)
                {
                    game.players[key_message.ClientId].EquipItemByIndex(key_message.ItemIndex.Value);
                    return true;
                }

                return false;
            }

            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }

    public class UnequipItem : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "U")
            {
                if (key_message.HandIndex == 0)
                {
                    game.players[key_message.ClientId].Unequip_item(0);
                    return true;
                }
                else if (key_message.HandIndex == 1)
                {
                    game.players[key_message.ClientId].Unequip_item(1);
                    return true;
                }
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }
    public class Throw_inventory : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "Z")
            {
                game.players[key_message.ClientId].Throw_inventory(game.map, game.items);
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }

    public class Drink_potion : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "T")
            {
                game.players[key_message.ClientId].Drink_potion();
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }
    public class NormalAttackHandler : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "N")
            {
                game.players[key_message.ClientId].CurrentAttackVisitor = new NormalAttack(game.players[key_message.ClientId]);
                return true;
            }
            else if(nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }
    public class StealthAttackHandler : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "H")
            {
                game.players[key_message.ClientId].CurrentAttackVisitor = new StealthAttack(game.players[key_message.ClientId]);
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }
    public class MagicAttackHandler : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "M")
            {
                game.players[key_message.ClientId].CurrentAttackVisitor = new MagicAttack(game.players[key_message.ClientId]);
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }

    public class Attack : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            if (key_message.Key == "F")
            {
                Enemy? nearbyEnemy = game.enemies.FirstOrDefault(e =>(Math.Abs(e.x - game.players[key_message.ClientId].x) + Math.Abs(e.y - game.players[key_message.ClientId].y)) == 1);
                if (nearbyEnemy == null)
                {
                    return true;
                }

                int damage_done = Math.Max(0, game.players[key_message.ClientId].Damage - nearbyEnemy.Defence);
                nearbyEnemy.Health -= damage_done;
                if (nearbyEnemy.Health <= 0)
                {
                    game.enemies.Remove(nearbyEnemy);
                    return true;
                }
                int damage_back = Math.Max(0, nearbyEnemy.Damage - game.players[key_message.ClientId].Defence);
                game.players[key_message.ClientId].Health -= damage_back;

                if (game.players[key_message.ClientId].Health <= 0)
                {
                    game.players[key_message.ClientId].Die();
                }
                return true;
            }
            else if (nextHandler != null)
            {
                return nextHandler.Handle(key_message, game);
            }
            return false;
        }
    }
    public class TerminatorHandler : Handler
    {
        public override bool Handle(KeyInputMessage key_message, Game_2 game)
        {
            
            return false;
        }
    }

}
