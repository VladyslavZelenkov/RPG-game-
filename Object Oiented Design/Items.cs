using System;
using System.Collections.Generic;
using System.Linq;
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


    public class Potion
    {
        public int x { get; set; }
        public int y { get; set; }
        public string Name { get; set; }
        public char Symbol { get; set; }

        public Potion(int x, int y, string name, char symbol)
        {
            this.x = x;
            this.y = y;
            this.Name = name;
            this.Symbol = symbol;
        }

    }



}
