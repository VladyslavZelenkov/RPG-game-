using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public interface IBehavior
    {
        public void Behave(Enemy enemy, List<Player> players, char[,] map);
    }
    public class CalmBehavior : IBehavior
    {
        public void Behave(Enemy enemy, List<Player> players, char[,] map)
        {
        }
    }
    public class AggressiveBehavior : IBehavior
    {
        public void Behave(Enemy enemy, List<Player> players, char[,] map)
        {
            Player? target = players
                .OrderBy(p => Math.Abs(p.x - enemy.x) + Math.Abs(p.y - enemy.y))
                .FirstOrDefault();

            if (target == null) return;

            if (Math.Abs(target.x - enemy.x) + Math.Abs(target.y - enemy.y) > 6)
            {
                return;
            }

            int dx = target.x - enemy.x;
            int dy = target.y - enemy.y;

            int moveX = dx != 0 ? dx / Math.Abs(dx) : 0;
            int moveY = dy != 0 ? dy / Math.Abs(dy) : 0;

            int newX = enemy.x + moveX;
            int newY = enemy.y + moveY;

            if (IsValidMove(newX, newY, map, players))
            {
                enemy.x = newX;
                enemy.y = newY;
            }
        }

        private bool IsValidMove(int x, int y, char[,] map, List<Player> players)
        {
            if (players.Any(p => p.x == x && p.y == y))
                return false;

            return x >= 0 && x < map.GetLength(1) &&
                   y >= 0 && y < map.GetLength(0) &&
                   map[y, x] == ' ';
        }
    }
    public class SkittishBehavior : IBehavior
    {
        public void Behave(Enemy enemy, List<Player> players, char[,] map)
        {
            Player? target = players
                .OrderBy(p => Math.Abs(p.x - enemy.x) + Math.Abs(p.y - enemy.y))
                .FirstOrDefault();

            if (target == null) return;
            if(Math.Abs(target.x - enemy.x) + Math.Abs(target.y - enemy.y)>4)
            {
                return;
            }
            int dx = enemy.x - target.x;
            int dy = enemy.y - target.y;

            int moveX = dx != 0 ? dx / Math.Abs(dx) : 0;
            int moveY = dy != 0 ? dy / Math.Abs(dy) : 0;

            int newX = enemy.x + moveX;
            int newY = enemy.y + moveY;

            if (IsValidMove(newX, newY, map, players))
            {
                enemy.x = newX;
                enemy.y = newY;
            }
        }

        public bool IsValidMove(int x, int y, char[,] map, List<Player> players)
        {
            if (players.Any(p => p.x == x && p.y == y))
                return false;

            return x >= 0 && x < map.GetLength(1) &&
                   y >= 0 && y < map.GetLength(0) &&
                   map[y, x] == ' ';
        }
    }
    public class Enemy
    {
        public int x { get; set; }
        public int y { get; set; }

        public string Name { get; set; }
        public char Symbol { get; set; }
        public int Health { get; set; }
        public int Defence { get; set; }
        public int Damage { get; set; }

        public IBehavior Behavior { get; set; }

        public Enemy(int _x, int _y, string name, char symbol, int health, int defence, int attackDamage, IBehavior behavior)
        {
            x = _x;
            y = _y;
            Name = name;
            Symbol = symbol;
            Health = health;
            Defence = defence;
            Damage = attackDamage;
            Behavior = behavior;
        }
        public void Attack(Player player)
        {
            int damage = Math.Max(0, this.Damage - player.Defence);
            player.Health -= damage;
        }

        public void Act(List<Player> players, char[,] map)
        {
            if (Health < 5)
            {
                Behavior = new SkittishBehavior();
            }
            Behavior.Behave(this, players, map);
            foreach (var player in players)
            {
                int dx = Math.Abs(this.x - player.x);
                int dy = Math.Abs(this.y - player.y);

                if (dx + dy == 1)
                {
                    this.Attack(player);
                    if (player.Health <= 0)
                    {
                        player.Die();
                    }
                    return;
                }

            }
        }
    }
}
