using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fishing.Scripts.Upgrades
{
    internal static class UpgradesManager
    {
        public static Dictionary<Upgrade, int> upgradesContainer { get; private set; }
        static UpgradesManager()
        {
            upgradesContainer = new Dictionary<Upgrade, int>();
            upgradesContainer.Add(Upgrades.marketingUpgrade, 1);
            upgradesContainer.Add(Upgrades.accountantUpgrade, 1);
            upgradesContainer.Add(Upgrades.fishingRodUpgrade, 1);
        }
        public static void Upgrade(Type upgradeType,out bool success)
        {
            Upgrade @object = GetUpgrade(upgradeType);
            int currentLevel = upgradesContainer[@object];

            if (@object.costPerLevels.Length == currentLevel) { success = false; return; }
            if (Game1.player.money >= @object.costPerLevels[currentLevel])
            {
                Game1.player.GiveMoney(-@object.costPerLevels[currentLevel]);
                upgradesContainer[@object] += 1;
                @object.SetUpgradeToNextlevel();
                success = true;
            }
            else
            {
                success = false;
            }
        }
        public static Upgrade GetUpgrade(Type upgradeType)
        {
            return upgradesContainer.FirstOrDefault(p => p.Key.GetType() == upgradeType).Key;
        }
        public static Upgrade GetUpgrade<T>()
        {
            return upgradesContainer.FirstOrDefault(p => p.Key.GetType()== typeof(T)).Key;
        }
    }
}
