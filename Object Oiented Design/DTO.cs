using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Oiented_Design
{
    public class KeyInputMessage
    {
        public int ClientId { get; set; }
        public string Key { get; set; }
        public int? ItemIndex { get; set; }
        public int? HandIndex { get; set; }
    }
    public class GameViewDTO
    {
        public int ClientId { get; set; }
        public List<string> Map { get; set; }
        public List<string> PlayerStats { get; set; } 
        public List<string> InventoryItems { get; set; }
        public List<string> EquippedItems { get; set; } 
        public List<string> ActiveEffects { get; set; }
        public List<string> Instructions { get; set; }

    }


}
