using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Object_Oiented_Design
{
    public interface IVisitor
    {
        public void Visit(HeavyWeapon weapon);
        public void Visit(LightWeapon weapon);
        public void Visit(MagicWeapon weapon);

        public int GetDamage();
    }

    public class NormalAttack : IVisitor
    {
        public int damage;
        public Player player;

        public NormalAttack(Player player)
        {
            this.player = player;
        }
        public void Visit (HeavyWeapon weapon)
        {
            damage = weapon.Damage + player.Strength + player.Aggression;
        }
        public void Visit (LightWeapon weapon)
        {
            damage = weapon.Damage + player.Luck + player.Dexterity;
        }
        public void Visit (MagicWeapon weapon)
        {
            damage = 1;
        }
        public int GetDamage() => damage;
    }

    public class StealthAttack : IVisitor
    {
        public int damage;
        public Player player;

        public StealthAttack(Player player)
        {
            this.player = player;
        }
        public void Visit(HeavyWeapon weapon)
        {
            damage = (weapon.Damage + player.Strength + player.Aggression)/2;
        }
        public void Visit(LightWeapon weapon)
        {
            damage = 2*(weapon.Damage + player.Luck + player.Dexterity);
        }
        public void Visit(MagicWeapon weapon)
        {
            damage = 1;
        }
        public int GetDamage() => damage;
    }
    public class MagicAttack : IVisitor
    {
        public int damage;
        public Player player;

        public MagicAttack(Player player)
        {
            this.player = player;
        }
        public void Visit(HeavyWeapon weapon)
        {
            damage = 1;
        }
        public void Visit(LightWeapon weapon)
        {
            damage = 1;
        }
        public void Visit(MagicWeapon weapon)
        {
            damage = weapon.Damage + 2*player.Wisdom;
        }
        public int GetDamage() => damage;
    }

    public class Defence_Visitor : IVisitor
    {
        public int defence;
        public Player player;


        public Defence_Visitor(Player player)
        {
            this.player = player;
        }
        public void Visit(HeavyWeapon weapon)
        {
            switch (player.CurrentAttackVisitor)
            {
                case NormalAttack: defence = player.Strength + player.Luck; break;
                case StealthAttack: defence = player.Strength; break;
                case MagicAttack: defence = player.Luck; break;
                default: defence = 0; break;
            }
        }

        public void Visit(LightWeapon weapon)
        {
            switch (player.CurrentAttackVisitor)
            {
                case NormalAttack: defence = defence = player.Dexterity + player.Luck; break;
                case StealthAttack: defence = player.Dexterity; break;
                case MagicAttack: defence = player.Luck; break;
                default: defence = 0; break;
            }
        }
        public void Visit(MagicWeapon weapon)
        {
            switch (player.CurrentAttackVisitor)
            {
                case NormalAttack: defence = player.Dexterity + player.Luck; break;
                case StealthAttack: defence = 0; break;
                case MagicAttack: defence = player.Wisdom * 2; break;
                default: defence = 0; break;
            }
        }

        public int GetDamage() => 0;
        public int GetDefence() => defence;
    }
}
