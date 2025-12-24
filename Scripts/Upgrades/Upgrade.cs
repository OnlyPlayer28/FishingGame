using Core.Components;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Upgrades
{
    public abstract class Upgrade
    {
        public UpgradeTypes upgradeType { get;private set; }
        public string upgradeName { get; private set; }

        public int[] costPerLevels { get; private set; }
        public string description { get; private set; }

        public string iconPath { get; private set; }
        public Rectangle iconBounds { get; private set; }

        public Upgrade(UpgradeTypes upgradeType,string upgradeName, int[] costPerLevels, string description, string iconPath, Rectangle iconBounds)
        {
            this.upgradeName = upgradeName;
            this.costPerLevels = costPerLevels;
            this.description = description;
            this.iconPath = iconPath;
            this.iconBounds = iconBounds;
            this.upgradeType = upgradeType;
        }
        public virtual void SetUpgradeToNextlevel(int levelToUpgradeTo)
        {

        }
        public Sprite GetSprite() => new Sprite(Vector2.Zero, iconBounds, iconPath);

    }
}
