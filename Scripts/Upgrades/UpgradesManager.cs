using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fishing.Scripts.Upgrades
{
    internal static class UpgradesManager
    {
        //TODO: THIS NEEDS TO BE SAVED TO A SAVE FILE
        public static Dictionary<Upgrade, int> upgradesContainer { get; private set; } 
        
        static UpgradesManager()
        {
            upgradesContainer = new Dictionary<Upgrade, int>()
        {
            {Upgrades.marketingUpgrade, 0 },
            {Upgrades.accountantUpgrade, 0 },
            {Upgrades.fishingRodUpgrade, 0},
            {Upgrades.newspaperAdUpgrade, 0 },
            {Upgrades.propertyPurchaseUpgrade, 0 }
        };

        }
        public static void OnSaveFileLoaded(Object o,SaveFileEventArgs e)
        {
            foreach (var item in e.saveFile.upgradesContainer)
            {
                Upgrade @object = upgradesContainer.First(p => item.Key == p.Key.GetType().ToString()).Key;
                if (@object != null)
                {
                    for (int i = 0; i < item.Value; i++)
                    {
                        upgradesContainer[@object] += 1;
                        //it should upgrade stuff, all the related data is loaded in, only the currentLevel needs adjusting
                        //@object.SetUpgradeToNextlevel(upgradesContainer[@object]);
                    }
                    //System.Diagnostics.Debug.WriteLine("its now level: "+ upgradesContainer[@object]);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("failed to load " + item.Key + " to level " + item.Value);
                }
            }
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
                @object.SetUpgradeToNextlevel(upgradesContainer[@object]);
                success = true;
            }
            else
            {
                success = false;
            }
        }
        public static Dictionary<string, int> SaveUpgrades()
        {
            Dictionary<string, int> @object = new Dictionary<string, int>();
            foreach (var item in upgradesContainer)
            {
                @object.Add(item.Key.GetType().ToString(), item.Value);
            }
            return @object;
        }
        public static Upgrade GetUpgrade(Type upgradeType)
        {
            return upgradesContainer.FirstOrDefault(p => p.Key.GetType().ToString() == upgradeType.ToString()).Key;
        }
        public static Upgrade GetUpgrade<T>()
        {
            return upgradesContainer.FirstOrDefault(p => p.Key.GetType()== typeof(T)).Key;
        }
    }
}
