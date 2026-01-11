using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Fishing.Scripts.Upgrades
{
    public enum UpgradeTypes
    {
        None=0,
        Marketing=1,
        Accountant=2,
        FishingRod=3,
        NewspaperAd = 4
    }
    static class Upgrades
    {
        public static MarketingUpgrade marketingUpgrade { get; } = new MarketingUpgrade(UpgradeTypes.Marketing,"Marketing",new int[] { 150,300,480},"MarketingDescription","Art/UI/UI",new Rectangle(74,85,10,10));
        public static AccountantUpgrade accountantUpgrade { get; } = new AccountantUpgrade(UpgradeTypes.Accountant,"Accountant", new int[] { 380 }, "AccountantDescription", "Art/UI/UI", new Rectangle(86,84, 8, 8));
        public static FishingRodUpgrade fishingRodUpgrade { get; } = new FishingRodUpgrade(UpgradeTypes.FishingRod,"FishingRod", new int[] { 85, 125, 250 }, "FishingRodDescription", "Art/UI/UI", new Rectangle(74, 93, 10, 10));
        public static NewspaperAdUpgrade newspaperAdUpgrade { get; } = new NewspaperAdUpgrade(UpgradeTypes.NewspaperAd, "NewspaperAdUpgrade", new int[] { 70 }, "NewspaperAdUpgradeDescription", "Art/UI/UI", new Rectangle(86, 95, 10, 10));

        public static PropertyPurchaseUpgarde propertyPurchaseUpgrade { get; } = new PropertyPurchaseUpgarde(UpgradeTypes.NewspaperAd, "PropertyPurchaseUpgrade", new int[] { 1200 }, "PropertyPurchaseUpgradeDescription", "Art/UI/UI", new Rectangle(94, 85, 10, 10));

    }
    public class MarketingUpgrade : Upgrade
    {
        public MarketingUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds) 
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }
        public override void SetUpgradeToNextlevel(int levelToUpgradeTo)
        {
            switch (levelToUpgradeTo)
            {
                case 2:
                    Game1.player.restaurantManager.customerManager.minTimeBetweenCustumers-=1.5f;
                    break;
                case 3:
                    Game1.player.restaurantManager.customerManager.minTimeBetweenCustumers -= 1f;
                    break;
                case 4:
                    Game1.player.restaurantManager.customerManager.minTimeBetweenCustumers -= .75f;
                    break;
                default:
                    break;
            }
        }
    }
    public class AccountantUpgrade : Upgrade
    {
        public AccountantUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds)
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }
        public override void SetUpgradeToNextlevel(int levelToUpgradeTo)
        {
            Game1.player.restaurantManager.taxPerCustomer = Game1.player.restaurantManager.taxPerCustomer - 1;
        }
    }
    public class FishingRodUpgrade : Upgrade
    {
        public FishingRodUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds)
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }
        public override void SetUpgradeToNextlevel(int levelToUpgradeTo)
        {
            switch (levelToUpgradeTo)
            {
                case 2:
                    Game1.player.fishingRodCatchRadius += .5f;
                    break;
                case 3:
                    Game1.player.fishingRodCatchRadius += .3f;
                    break;
                case 4:
                    Game1.player.fishingRodCatchRadius += .7f;
                    break;
                default:
                    break;
            }
        }
    }
    public class NewspaperAdUpgrade : Upgrade
    {
        public NewspaperAdUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds) 
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }

        public override void SetUpgradeToNextlevel(int levelToUpgradeTo)
        {
            Game1.player.restaurantManager.customerManager.minTimeBetweenCustumers -= .45f;
            Game1.player.hasPurchasedAdUpgrade = true;
        }
    }
    public class PropertyPurchaseUpgarde : Upgrade
    {
        public PropertyPurchaseUpgarde(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds)
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }

        public override void SetUpgradeToNextlevel(int levelToUpgradeTo)
        {
            Game1.player.restaurantManager.rent = 0;
        }
    }
}
