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
        public static MarketingUpgrade marketingUpgrade { get; } = new MarketingUpgrade(UpgradeTypes.Marketing,"Marketing",new int[] { 25,75,100},"MarketingDescription","",new Rectangle(0,0,0,0));
        public static AccountantUpgrade accountantUpgrade { get; } = new AccountantUpgrade(UpgradeTypes.Accountant,"Accountant", new int[] { 380 }, "AccountantDescription", "", new Rectangle(0, 0, 0, 0));
        public static FishingRodUpgrade fishingRodUpgrade { get; } = new FishingRodUpgrade(UpgradeTypes.FishingRod,"FishingRod", new int[] { 25, 75, 100 }, "FishingRodDescription", "", new Rectangle(0, 0, 0, 0));
        public static NewspaperAdUpgrade newspaperAdUpgrade { get; } = new NewspaperAdUpgrade(UpgradeTypes.NewspaperAd, "NewspaperAdUpgrade", new int[] { 100 }, "NewspaperAdUpgradeDescription", "", new Rectangle(0, 0, 0, 0));

        public static PropertyPurchaseUpgarde propertyPurchaseUpgrade { get; } = new PropertyPurchaseUpgarde(UpgradeTypes.NewspaperAd, "PropertyPurchaseUpgrade", new int[] { 1200 }, "PropertyPurchaseUpgradeDescription", "", new Rectangle(0, 0, 0, 0));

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
                    break;
                case 3:
                    break;
                case 4:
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
