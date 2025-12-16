using Core.InventoryManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.SaveSystem
{
    public class SaveFile
    {
        public List<InventoryItemHolder> inventory;
        public int money;
        public DateHolder date;
        public int totalDaysSinceStart;
    }
}
