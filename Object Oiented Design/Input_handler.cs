using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Object_Oiented_Design
{
    public abstract class InputHandler
    {
        public InputHandler next;

        public void SetNext(InputHandler nextHandler)
        {
            next = nextHandler;
        }

        public abstract KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game);
    }

    public class InputHandlerChain
    {
        private InputHandler head;

        public InputHandlerChain()
        {

            InputHandler moveUp = new Input_MoveUp();
            InputHandler current = moveUp;

            current = Add(current, new Input_MoveDown());
            current = Add(current, new Input_MoveLeft());
            current = Add(current, new Input_MoveRight());


            current = Add(current, new Input_PickUpItem());


            current = Add(current, new Input_EquipItem());
            current = Add(current, new Input_UnequipItem());
            current = Add(current, new Input_NormalAttackHandler());
            current = Add(current, new Input_StealthAttackHandler());
            current = Add(current, new Input_MagicAttackHandler());

            current = Add(current, new Input_Drink_potion());

            current = Add(current, new Input_Throw_inventory());
            current = Add(current, new Input_Attack());


            Add(current, new Input_TerminatorHandler());

            head = moveUp;
        }
        private InputHandler Add(InputHandler current, InputHandler next)
        {
            current.SetNext(next);
            return next;
        }

        public KeyInputMessage? HandleInput(ConsoleKey key, int clientId, GameViewDTO game)
        {
            return head.Handle(key, clientId, game);
        }
    }


    public class Input_MoveUp : InputHandler
    {

        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.W)
            {
                
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }
            else if(next !=null)
            {
                return next.Handle(key, clientId, game);  
            }
            return null;
        }
    }


    public class Input_MoveLeft : InputHandler
    {

        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.A)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }
            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }
    public class Input_MoveDown : InputHandler
    {

        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.S)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }
            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }

    public class Input_MoveRight : InputHandler
    {

        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.D)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }
            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }


    public class Input_PickUpItem : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.E)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null; 
        }
    }

    public class Input_EquipItem : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.I)
            {

                int? selectedIndex = InventorySelector.Select(game.InventoryItems, "Choose an item to equip:");

                if (selectedIndex == null)
                    return null;


                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper(), 
                    ItemIndex = selectedIndex
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }

    public class Input_UnequipItem : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.U)
            {
                ConsoleView.Instance.WriteLine(42, 1, "Choose a hand to unequip from (0 or 1)");
                ConsoleKey key_2 = Console.ReadKey(true).Key;
                if (key_2 == ConsoleKey.D0)
                {
                    return new KeyInputMessage
                    {
                        ClientId = clientId,
                        Key = key.ToString().ToUpper(),
                        HandIndex = 0
                    };

                }
                else if (key_2 == ConsoleKey.D1)
                {
                    return new KeyInputMessage
                    {
                        ClientId = clientId,
                        Key = key.ToString().ToUpper(),
                        HandIndex = 1
                    };
                }
            }
            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }
    public class Input_Throw_inventory : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.Z)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }

    public class Input_Drink_potion : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.T)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }
    public class Input_NormalAttackHandler : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.N)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }
    public class Input_StealthAttackHandler : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.H)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }
    public class Input_MagicAttackHandler : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.M)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }

    public class Input_Attack : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {
            if (key == ConsoleKey.F)
            {
                return new KeyInputMessage
                {
                    ClientId = clientId,
                    Key = key.ToString().ToUpper()
                };
            }

            else if (next != null)
            {
                return next.Handle(key, clientId, game);
            }
            return null;
        }
    }
    public class Input_TerminatorHandler : InputHandler
    {
        public override KeyInputMessage? Handle(ConsoleKey key, int clientId, GameViewDTO game)
        {

            return null;
        }
    }

}
