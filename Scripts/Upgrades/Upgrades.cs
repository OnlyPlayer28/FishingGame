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
        FishingRod=3
    }
    static class Upgrades
    {
        public static MarketingUpgrade marketingUpgrade { get; } = new MarketingUpgrade(UpgradeTypes.Marketing,"Marketing",new int[] { 25,75,100,101},"MarketingDescription","",new Rectangle(0,0,0,0));
        public static AccountantUpgrade accountantUpgrade { get; } = new AccountantUpgrade(UpgradeTypes.Accountant,"Accountant", new int[] { 25, 75, 100 }, "AccountantDescription", "", new Rectangle(0, 0, 0, 0));
        public static FishingRodUpgrade fishingRodUpgrade { get; } = new FishingRodUpgrade(UpgradeTypes.FishingRod,"FishingRod", new int[] { 25, 75, 100 }, "FishingRodDescription", "", new Rectangle(0, 0, 0, 0));

    }
    public class MarketingUpgrade : Upgrade
    {
        public MarketingUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds) 
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }
        public override void SetUpgradeToNextlevel()
        {

        }
    }
    public class AccountantUpgrade : Upgrade
    {
        public AccountantUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds)
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }
        public override void SetUpgradeToNextlevel()
        {

        }
    }
    public class FishingRodUpgrade : Upgrade
    {
        public FishingRodUpgrade(UpgradeTypes upgradeType, string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds)
            : base(upgradeType, upgradeName, costPerLevels, description, iconPath, iconBounds)
        {

        }
        public override void SetUpgradeToNextlevel()
        {

        }
    }
}
