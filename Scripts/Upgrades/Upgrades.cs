using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Fishing.Scripts.Upgrades
{
    static class Upgrades
    {
        public static Upgrade marketingUpgrade { get; } = new Upgrade("Marketing",new int[] { 25,75,100},"MarketingDescription","",new Rectangle(0,0,0,0));
        public static Upgrade accountantUpgrade { get; } = new Upgrade("Accountant", new int[] { 25, 75, 100 }, "AccountantDescription", "", new Rectangle(0, 0, 0, 0));
        public static Upgrade fishingRodUpgrade { get; } = new Upgrade("FishingRod", new int[] { 25, 75, 100 }, "FishingRodDescription", "", new Rectangle(0, 0, 0, 0));

    }
}
