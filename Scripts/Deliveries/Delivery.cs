using Core.InventoryManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Deliveries
{
    internal struct Delivery
    {
        public InventoryItemHolder[] itemsToDeliver;
        public int deliverByInDays;
        public int deliveryBonus;

    }
}
