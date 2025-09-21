using Core.Components;
using Core.UI;
using Fishing.Scripts.Upgrades;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI.PauseScreenMenus
{
    class UpgradesMenu : IMenu
    {
        private Dictionary<Upgrade,int> upgrades;
        private UpgradeContainer[] upgradeContainers;
        public UpgradesMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            upgrades = new Dictionary<Upgrade, int>();
            upgrades.Add(Upgrades.Upgrades.marketingUpgrade, 3);
            upgrades.Add(Upgrades.Upgrades.accountantUpgrade, 2);
            upgrades.Add(Upgrades.Upgrades.fishingRodUpgrade, 1);

            upgradeContainers = new UpgradeContainer[]
            {
                new UpgradeContainer(this.position,this.size,this.layer,canvas,Upgrades.Upgrades.marketingUpgrade),
                new UpgradeContainer(this.position+new Vector2(0,11),this.size,this.layer,canvas,Upgrades.Upgrades.accountantUpgrade),
                new UpgradeContainer(this.position+new Vector2(0,22),this.size,this.layer,canvas,Upgrades.Upgrades.fishingRodUpgrade)
            };

            foreach (var item in upgradeContainers)
            {
                item.SetCurrentLevel(upgrades[item.upgradeInfo]);
                item.OnDropdownOpenedEvent += OnDropdownOpened;
            }
            LoadContent(Game1.contentManager);
        }
        private void OnDropdownOpened(Object o,EventArgs e)
        {
            foreach (var item in upgradeContainers)
            {
                if(item != o) { item.TurnOffDropdownArea(); }
            }
        }
        public override void LoadContent(ContentManager contentManager)
        {
            for (int i = 0; i < upgradeContainers.Length; i++)
            {
                upgradeContainers[i].LoadContent(contentManager);
            }
            base.LoadContent(contentManager);
        }
        public override IActive SetActive(bool active)
        {
            for (int i = 0; i < upgradeContainers.Length; i++)
            {
                upgradeContainers[i].SetActive(active);
            }
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < upgradeContainers.Length; i++)
            {
                upgradeContainers[i].Draw(spriteBatch);
            }
            base.Draw(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            for (int i = 0; i < upgradeContainers.Length; i++)
            {
                upgradeContainers[i].Update(gameTime);
            }
            base.Update(gameTime);
        }
    }
}
