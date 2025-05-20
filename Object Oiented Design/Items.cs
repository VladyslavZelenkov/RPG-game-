using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Object_Oiented_Design
{
    public interface IItem
    {
        int x { get; set; }
        int y { get; set; }
        string Name { get; }
        char Symbol { get; }
        int Damage { get; }
        bool Holdable { get; }
        bool TwoHanded { get; }
        IVisitableItem? Get_visitable();
    }

    public interface IVisitableItem : IItem
    {
       void Accept(IVisitor visitor);
    }

    public class HeavyWeapon : Item, IVisitableItem
    {
        public HeavyWeapon(int x, int y, string name, char symbol, bool twoHanded = true, int damage = 0)
        : base(x, y, name, symbol, true, twoHanded, damage) { }

        public void Accept(IVisitor visitor) => visitor.Visit(this);
        public override IVisitableItem? Get_visitable()
        {

            return this;
        }
    }

    public class LightWeapon : Item, IVisitableItem
    {
        public LightWeapon(int x, int y, string name, char symbol, bool twoHanded = false, int damage = 0)
        : base(x, y, name, symbol, true, twoHanded, damage) { }

        public void Accept(IVisitor visitor) => visitor.Visit(this);
        public override IVisitableItem? Get_visitable()
        {
            return this;
        }
    }
    public class MagicWeapon : Item, IVisitableItem
    {
        public MagicWeapon(int x, int y, string name, char symbol, bool twoHanded = false, int damage = 0)
        : base(x, y, name, symbol, true, twoHanded, damage) { }

        public void Accept(IVisitor visitor) => visitor.Visit(this);
        public override IVisitableItem? Get_visitable()
        {
            return this;
        }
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
            x = _x;
            y = _y;
            Name = name;
            Symbol = symbol;
            Holdable = holdable;
            TwoHanded = twoHanded;
            Damage = damage;
        }

        public virtual IVisitableItem? Get_visitable() => null;
    }


    public abstract class ItemDecorator : IItem
    {
        protected IItem _item;

        public ItemDecorator(IItem item)
        {
            _item = item;
        }

        public virtual int x { get => _item.x; set => _item.x = value; }
        public virtual int y { get => _item.y; set => _item.y = value; }
        public virtual char Symbol => _item.Symbol;
        public virtual string Name => _item.Name;
        public virtual int Damage => _item.Damage;
        public virtual bool Holdable => _item.Holdable;
        public virtual bool TwoHanded => _item.TwoHanded;

        public virtual IVisitableItem? Get_visitable() => _item.Get_visitable();
    }


    public class UnluckyDecorator : ItemDecorator
    {
        public UnluckyDecorator(IItem item) : base(item) { }
        public override string Name => _item.Name + "(Unlucky)";
        public override int Damage => _item.Damage - 5;

    }

    public class PowerfulDecorator : ItemDecorator
    {
        public PowerfulDecorator(IItem item) : base(item) { }
        public override string Name => _item.Name + "(Powerful)";
        public override int Damage => _item.Damage + 5;
        
    }
    public class CursedDecorator : ItemDecorator
    {
        public CursedDecorator(IItem item) : base(item) { }
        public override string Name => _item.Name + " (Cursed)";
        public override int Damage => _item.Damage - 10;
    }
    public class LightDecorator : ItemDecorator
    {
        public LightDecorator(IItem item) : base(item) { }
        public override string Name => _item.Name + " (Light)";
        public override bool TwoHanded => false;
    }



    public interface IPotionEffect : IObserver
    {
        public void ApplyEffect(Player player);
        void RemoveEffect(Player player);
        public string NewName(string name);
        public int Get_duration();
        public void Update(Player player);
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


        public HealingEffect()
        {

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

        public void Update(Player player)
        {
            duration--;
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

        public StrengthEffect() { }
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
        public void Update(Player player)
        {
            duration--;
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
        private int? originalLuck = null;

        public void ApplyEffect(Player player)
        {
            if (originalLuck == null)
            {
                originalLuck = player.Luck;
            }

            player.Luck += 1;
        }

        public void RemoveEffect(Player player)
        {
            if (originalLuck.HasValue)
            {
                player.Luck = originalLuck.Value;
            }
        }

        public string NewName(string name)
        {
            return "Lucky " + name;
        }

        public int Get_duration()
        {
            return duration;
        }

        public void Update(Player player)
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

    //public class LuckyEffect : IPotionEffect
    //{
    //    private int duration = 5;

    //    private int original_luck;

    //    public LuckyEffect()
    //    {
    //        this.player = player;
    //        original_luck = player.Luck;
    //    }

    //    public void ApplyEffect(Player player)
    //    {
    //        player.Luck += 1;
    //    }

    //    public void RemoveEffect(Player player)
    //    {
    //        player.Luck = original_luck;
    //    }

    //    public string NewName(string name)
    //    {
    //        return "Lucky " + name;
    //    }

    //    public int Get_duration()
    //    {
    //        return duration;
    //    }

    //    public void Update()
    //    {
    //        duration--;
    //        if (duration > 0)
    //        {
    //            player.Luck += 1;
    //        }
    //        else
    //        {
    //            RemoveEffect(player);
    //            player.Delete(this);

    //        }
    //    }
    //}


}
