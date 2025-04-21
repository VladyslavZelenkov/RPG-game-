using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public class Enemy
    {
        public int x { get; set; }
        public int y { get; set; }

        public string Name { get; set; } 
        public char Symbol { get; set; } 
        public int Health { get; set; } 

        public int Defence { get; set; }
        public int Damage { get; set; }

        public Random rand = new Random();
        public Enemy(int _x, int _y, string name, char symbol, int health, int defence, int attackDamage)
        {
            x = _x;
            y = _y;
            Name = name;
            Symbol = symbol;
            Health = health;
            Defence = defence;
            Damage = attackDamage;
        }

        public void Move(Dungeon dungeon)
        {
            int dx = rand.Next(-1, 2); 
            int dy = rand.Next(-1, 2); 

            int newX = x + dx;
            int newY = y + dy;


            if (newX >= 0 && newX < dungeon.width && newY >= 0 && newY < dungeon.height &&
                dungeon.map[newY, newX] == ' ')
            {
    
                x = newX;
                y = newY;

            }
        }

    }
}
