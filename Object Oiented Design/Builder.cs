using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public class Rectangle
    {
        public int x, y, width, height;

        public int CenterX => x + width / 2;
        public int CenterY => y + height / 2;

        public (int, int) r_t => (x + width, y);
        public (int, int) l_t => (x, y);
        public (int, int) r_b => (x + width, y + height);
        public (int, int) l_b => (x, y + height);

        public Rectangle(int _x, int _y, int _width, int _height)
        {
            x = _x;
            y = _y;
            width = _width;
            height = _height;
        }

        //public bool intersects(Rectangle other)
        //{
        //    if (r_b.Item2>=other.r_t.Item2 || r_t.Item2 <= other.r_b.Item2 || l_t.Item1>=other.r_t.Item1 || r_t.Item1 <= other.l_t.Item1)
        //    {
        //        return false;
        //    }
        //    return true;
        //}
        public bool intersects(Rectangle other)
        {

            return !(this.x + this.width <= other.x ||
                     this.x >= other.x + other.width ||
                     this.y + this.height <= other.y ||
                     this.y >= other.y + other.height);
        }
    }
    public class Dungeon
    {

        public char[,] map { get; private set; }
        public int width;
        public int height;
        public List<IItem> items { get; private set; } = new List<IItem>();
        public List<Enemy> enemies { get; private set; } = new List<Enemy>();
        public List<Potion> potions { get; private set; } = new List<Potion>();

        public Dungeon(int _width, int _height)
        {
            map = new char[_height, _width];
            width = _width;
            height = _height;
        }
    }


    public interface IDungeonBuilder
    {
        //void Reset();
        //void BuildEmptyDungeon();
        DungeonBuilder BuildFilledDungeon();
        DungeonBuilder Chambers(int roomCount);
        void AddCentralRoom();
        DungeonBuilder ConnectRooms();
        DungeonBuilder AddItems();
        DungeonBuilder AddEnemies();
        Dungeon BuildStructuredDungeon();
        Dungeon Build();
    }


    public class DungeonBuilder : IDungeonBuilder
    {
        public Dungeon dungeon;
        public Random rand = new Random();
        public List<Rectangle> rooms = new List<Rectangle>();
        public Rectangle central_room;
        public DungeonBuilder()
        {
            dungeon = new Dungeon(40, 20); 
        }

        public static DungeonBuilder BuildEmptyDungeon()
        {
            return new DungeonBuilder();
        }

        public DungeonBuilder BuildFilledDungeon()
        {
            for (int y = 0; y < dungeon.map.GetLength(0); y++)
                for (int x = 0; x < dungeon.map.GetLength(1); x++)
                    dungeon.map[y, x] = '█';
            return this;
        }
        public DungeonBuilder SetSize(int width, int height)
        {
            dungeon = new Dungeon(width, height);
            return this;
        }

        public DungeonBuilder Chambers(int roomCount)
        {
            rooms.Clear();

            Rectangle startRoom = new Rectangle(1, 1, 5, 5);
            rooms.Add(startRoom);
            AddChamber(startRoom);

            AddCentralRoom();

            int attempts = 0;

            for (int i = 0; i < roomCount; i++)
            {
                bool roomAdded = false;
                // attempts = 0;

                while (!roomAdded)
                {
                    int w = rand.Next(4, 8);
                    int h = rand.Next(4, 8);
                    int x = rand.Next(1, dungeon.width - w - 1);
                    int y = rand.Next(1, dungeon.height - h - 1);

                    Rectangle newRoom = new Rectangle(x, y, w, h);

                    if (!newRoom.intersects(central_room))
                    {
                        rooms.Add(newRoom);
                        AddChamber(newRoom);
                        roomAdded = true;
                    }


                    //attempts++; 
                }
            }

            return this;
        }

        public void AddChamber(Rectangle room)
        {
            for (int y = room.y; y < room.y + room.height; y++)
            {
                for (int x = room.x; x < room.x + room.width; x++)
                {
                    dungeon.map[y, x] = ' ';
                }
            }
        }

        public DungeonBuilder ConnectRooms()
        {
            for (int i = 1; i < rooms.Count; i++)
            {
                Rectangle prev = rooms[i - 1];
                Rectangle current = rooms[i];

                int x1 = prev.CenterX;
                int y1 = prev.CenterY;
                int x2 = current.CenterX;
                int y2 = current.CenterY;

                if (rand.Next(2) == 0)
                {
                    CarvePath(x1, y1, x2, y1);
                    CarvePath(x2, y1, x2, y2);
                }
                else
                {
                    CarvePath(x1, y1, x1, y2);
                    CarvePath(x1, y2, x2, y2);
                }
            }
            return this;
        }


        private void CarvePath(int x1, int y1, int x2, int y2)
        {
            int dx = Math.Sign(x2 - x1);
            int dy = Math.Sign(y2 - y1);

            while (x1 != x2 || y1 != y2)
            {
                dungeon.map[y1, x1] = ' ';

                if (x1 != x2)
                {
                    x1 += dx;
                }
                else if (y1 != y2)
                {
                    y1 += dy;
                }
            }
        }


        public void AddCentralRoom()
        {
            int mapCenterX = dungeon.map.GetLength(1) / 2;
            int mapCenterY = dungeon.map.GetLength(0) / 2;

            int w = 10, h = 10;
            int dx = mapCenterX - w / 2;
            int dy = mapCenterY - h / 2;

            Rectangle centralRoom = new Rectangle(10, 5, 20, 10);
            central_room = centralRoom;
            rooms.Add(centralRoom);
            AddChamber(centralRoom);
   
        }


        public DungeonBuilder AddPotions(Player player)
        {
            List<Func<Player, IPotionEffect>> potionEffects = new List<Func<Player, IPotionEffect>>
            {
                p => new HealingEffect(p),
                p => new StrengthEffect(p),
                p => new LuckyEffect(p)
            };

            int potions = 3;

            for (int i = 0; i < potions; i++)
            {
                int x, y;
                do
                {
                    x = rand.Next(1, dungeon.width - 1);
                    y = rand.Next(1, dungeon.height - 1);
                }
                while (dungeon.map[y, x] != ' ' && dungeon.items.Any(it => it.x == x && it.y == y) && dungeon.enemies.Any(it => it.x == x && it.y == y));

                dungeon.map[y, x] = ' ';

                IPotionEffect selectedEffect = potionEffects[rand.Next(potionEffects.Count)](player);

                Potion newPotion = new Potion(x, y, "Potion", 'o', selectedEffect);

                dungeon.potions.Add(newPotion);
            }

            return this;
        }

        public DungeonBuilder AddItems()
        {
            List<IVisitableItem> possible_items_with_modifiers = new List<IVisitableItem>
            {
                new LightWeapon(0, 0, "Basic Sword", '/', false, 10),
                new LightWeapon(0, 0, "Strong Sword", '!', false, 15),
                new HeavyWeapon(0, 0, "Legendary Sword", '*', true, 25),
                new MagicWeapon(0, 0, "Magic Wand", '`', false, 25)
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
                    x = rand.Next(1, dungeon.width - 1);
                    y = rand.Next(1, dungeon.height - 1);
                }
                while (dungeon.map[y, x] != ' ' && dungeon.enemies.FirstOrDefault(it => it.x == x && it.y == y) != null && dungeon.potions.FirstOrDefault(it => it.x == x && it.y == y) != null);
                dungeon.map[y, x] = ' ';
                IItem selectedItem = possible_items_without_modifiers[rand.Next(possible_items_without_modifiers.Count)];
                dungeon.items.Add(new Item(x, y, selectedItem.Name, selectedItem.Symbol, selectedItem.Holdable, selectedItem.TwoHanded, selectedItem.Damage));
            }


            int item_quantity_with_modificators = 3;
            for (int i = 0; i < item_quantity_with_modificators; i++)
            {
                int x, y;
                do
                {
                    x = rand.Next(1, dungeon.width - 1);
                    y = rand.Next(1, dungeon.height - 1);
                }
                while (dungeon.map[y, x] != ' ' && dungeon.enemies.FirstOrDefault(it => it.x == x && it.y == y) != null && dungeon.potions.FirstOrDefault(it => it.x == x && it.y == y) != null);
                dungeon.map[y, x] = ' ';
                IVisitableItem selectedItem = possible_items_with_modifiers[rand.Next(possible_items_with_modifiers.Count)];
                IItem finalItem = selectedItem;
                int decorators_quantity = rand.Next(3);

                for (int d = 0; d < decorators_quantity; d++)
                {
                    finalItem = decorators[rand.Next(decorators.Count)](finalItem);
                }
                finalItem.x = x;
                finalItem.y = y;
                dungeon.items.Add(finalItem);
            }

            return this;
        }


        public DungeonBuilder AddWeapons()
        {
            List<Item> possible_items_with_modifiers = new List<Item>
            {

                new Item(0, 0, "Basic Sword", '/', true, false, 10),
                new Item(0, 0, "Strong Sword", '!', true, false, 15),
                new Item(0, 0, "Legendary Sword", '*', true, true, 25)
            };

            int item_quantity_with_modificators = 3;
            for (int i = 0; i < item_quantity_with_modificators; i++)
            {
                int x, y;
                do
                {
                    x = rand.Next(1, dungeon.width - 1);
                    y = rand.Next(1, dungeon.height - 1);
                }
                while (dungeon.map[y, x] != ' ' && dungeon.enemies.FirstOrDefault(it => it.x == x && it.y == y) != null && dungeon.potions.FirstOrDefault(it => it.x == x && it.y == y) != null);
                dungeon.map[y, x] = ' ';
                Item selectedItem = possible_items_with_modifiers[rand.Next(possible_items_with_modifiers.Count)];
                dungeon.items.Add(new Item(x, y, selectedItem.Name, selectedItem.Symbol, selectedItem.Holdable, selectedItem.TwoHanded, selectedItem.Damage));
            }
            return this;
        }



        public DungeonBuilder AddEnemies()
        {
            dungeon.enemies.Add(new Enemy(central_room.x, central_room.y, "Orc", '@', 10, 3, 20));
            return this;
        }

        public Dungeon Build()
        {
            return dungeon;
        }

        public DungeonBuilder Maze()
        {
            Stack<(int, int)> stack = new Stack<(int, int)>();

            dungeon.map[1, 1] = ' '; 
            stack.Push((1, 1));

            while (stack.Count > 0)
            {
                var (x, y) = stack.Peek();
                List<(int, int, int, int)> directions = new List<(int, int, int, int)>();

                foreach (var (dx, dy) in new (int, int)[] { (0, -2), (0, 2), (-2, 0), (2, 0) })
                {
                    int nx = x + dx, ny = y + dy;
                    if (IsValid(nx, ny) && IsValid(x + dx / 2, y + dy / 2))
                    {
                        directions.Add((nx, ny, x + dx / 2, y + dy / 2)); 
                    }
                }

                if (directions.Count > 0)
                {
                    var (nx, ny, ix, iy) = directions[rand.Next(directions.Count)];

                    dungeon.map[iy, ix] = ' '; 
                    dungeon.map[ny, nx] = ' '; 

                    stack.Push((nx, ny)); 
                }
                else
                {
                    stack.Pop(); 
                }
                
            }
            return this;
        }

        private bool IsValid(int x, int y)
        {
            return x > 0 && x < dungeon.width - 1 && y > 0 && y < dungeon.height - 1 && dungeon.map[y, x] == '█';
        }


        public Dungeon BuildStructuredDungeon()
        {
            
            BuildFilledDungeon();
            Chambers(5);
            //AddCentralRoom();
            ConnectRooms();
            AddItems();
            //BuildEmptyDungeon();
            return Build();
        }


    }


    public class InstructionsBuilder
    {
        private List<string> instructions;

        public InstructionsBuilder()
        {
            instructions = new List<string>();

        }
        public static InstructionsBuilder Build_empty_instructions()
        {
            return new InstructionsBuilder();
        }
        public InstructionsBuilder Move()
        {
            instructions.Add("Instructions: ");
            instructions.Add("W, A, S, D - Move Player");
            return this;
        }

        public InstructionsBuilder Items_to_pick(List<IItem> items)
        {
            if (items.Count > 0)
            {
                instructions.Add("E - Pick Up Item");
                instructions.Add("Q - Throw Item");
            }
            return this;
        }

        public InstructionsBuilder Items_eqipable(List<IItem> items)
        {
            if(items.FirstOrDefault(item => item.Holdable == true) != null)
            {
                instructions.Add("I - Equip item");
                instructions.Add("U - Unequip item");
            }
            
            return this;
        }

        public InstructionsBuilder Warnings(List<Enemy> enemies)
        {
            if (enemies.Count > 0)
            {
                instructions.Add("But beware: An orc is lurking somewhere nearby");
            }
            return this;
        }

        public List<string> Build()
        {
            return instructions;
        }
    }




}