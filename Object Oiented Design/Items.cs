using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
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
    public class Item : IItem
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
            x = _x;
            y = _y;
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



    public interface IPotionEffect : IObserver
    {
        public void ApplyEffect(Player player);
        void RemoveEffect(Player player);
        public string NewName(string name);
        public int Get_duration();
    }

    public class Potion : Item
    {
        public IPotionEffect? effect;
        public Potion(int x, int y, string name, char symbol, IPotionEffect effect = null, bool holdable = true):base(x, y, effect.NewName(name), symbol, holdable) 
        {
            this.effect = effect;
        }
        public void Use(Player player)
        {
            if (effect == null)
            {
                return;
            }
            effect.ApplyEffect(player);
            player.Add(effect);
            player.activePotions.Add(this, effect.Get_duration());
 
        }


    }


    public class HealingEffect : IPotionEffect
    {
        public int duration = 3;
        public Player player;

        public HealingEffect(Player player)
        {
            this.player = player;
        }

        public void ApplyEffect(Player player)
        {
            player.Health += 10;
        }

        public void RemoveEffect(Player player)
        {
        }

        public string NewName(string name)
        {
            return "Healing " + name;
        }
        public int Get_duration()
        {
            return duration;
        }

        public void Update()
        {
            duration -= 1;
            if (duration <= 0)
            {
                RemoveEffect(player);
                player.Delete(this);

            }
        }
    }

    public class StrengthEffect : IPotionEffect
    {
        public int duration = 5;
        public Player player;


        public StrengthEffect(Player player) { this.player = player; }
        public void ApplyEffect(Player player)
        {
            player.Strength += 5;
        }
        public void RemoveEffect(Player player)
        {
            player.Strength -= 5;
        }
        public string NewName(string name)
        {
            return "Strength " + name;
        }
        public int Get_duration()
        {
            return duration;
        }
        public void Update()
        {
            duration -= 1;
           
            if (duration <= 0)
            {
                RemoveEffect(player);
                player.Delete(this);

            }
        }
    }

    public class LuckyEffect : IPotionEffect
    {
        private int duration = 5;
        private Player player;

        private int original_luck;

        public LuckyEffect(Player player)
        {
            this.player = player;
            original_luck = player.Luck;
        }

        public void ApplyEffect(Player player)
        {
            player.Luck += 1;
        }

        public void RemoveEffect(Player player)
        {
            player.Luck = original_luck;
        }

        public string NewName(string name)
        {
            return "Lucky " + name;
        }

        public int Get_duration()
        {
            return duration;
        }

        public void Update()
        {
            duration--;
            if (duration > 0)
            {
                player.Luck += 1;
            }
            else
            {
                RemoveEffect(player);
                player.Delete(this);

            }
        }
    }


}
