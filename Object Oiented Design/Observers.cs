using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public interface IObserver
    { 
        public void Update(Player player); 
    }

    public interface ISubject
    {
        void Add(IObserver observer);
        void Delete(IObserver observer);
        void Notify();
    }


}
