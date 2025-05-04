using Core;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Upgrades
{
    public class UpgradeEventArgs : EventArgs
    {
        public Upgrade upgrade;
    }
    public class UpgradeContainer : IMenu
    {
        private Text upgradeName;
        private Text upgradeDescription;
        private Text upgradeCost;

        private Image icon;
        private Image backdrop;
        private Image dropdownBackdrop;

        private Button moreInfoDropdown;

        private Upgrade upgradeInfo;
        public EventHandler OnUpgradeEvent;

        private Sprite[] dropdownUI;
        public UpgradeContainer(Vector2 position, Vector2 size, float layer, Canvas canvas, Upgrade upgradeType,string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            upgradeInfo = upgradeType;
            icon = new Image(new Sprite(this.position+new Vector2(2,1), new Rectangle(0, 0, 10, 10), "Art/animationTest", layer: layer-.0001f),isActive:false);
            backdrop = new Image(new Rect(this.position + new Vector2(13, 1), new Vector2(this.size.X-15,10), Helper.HexToRgb("#542424"), true, layer).SetFillColor(Helper.HexToRgb("#6e3b34")),isActive:false);
            dropdownBackdrop = new Image(new Rect(this.position + new Vector2(2, 11), new Vector2(this.size.X-4 , 22), Helper.HexToRgb("#542424"), true, layer-.0002f).SetFillColor(Helper.HexToRgb("#6e3b34")), isActive: false);
            upgradeName = new Text(this.position + new Vector2(14, 1), Game1.GetLocalizedText(upgradeInfo.upgradeName), Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            moreInfoDropdown = new Button(new Sprite(this.position + new Vector2(size.X-7, 5), new Rectangle(56, 29, 5, 4), "Art/UI/UI", layer: layer - .0001f), false, "click").SetButtonName("dropdown").SetOrigin(Origin.Center);
            upgradeDescription = new Text(this.position + new Vector2(2, 11), Game1.GetLocalizedText(upgradeInfo.description), Color.Wheat, Game1.Font_24, layer: layer - .0002f);

            moreInfoDropdown.OnButtonClickEvent += OnButtonClick;

            dropdownUI = new Sprite[] { dropdownBackdrop.image };

            canvas.AddUIELement(icon);
            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(upgradeName);
            canvas.AddUIELement(dropdownBackdrop);
            canvas.AddClickableElement(moreInfoDropdown);
            canvas.AddTextElement(upgradeDescription);
        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "dropdown")
            {
                dropdownBackdrop.SetActive(!dropdownBackdrop.isActive);
                upgradeDescription.SetActive(!upgradeDescription.isActive);

                moreInfoDropdown.buttonSprite.rotation = MathHelper.ToRadians(dropdownBackdrop.isActive ? 180 : 0);

            }
        }
        public override void LoadContent(ContentManager contentManager)
        {
            icon.LoadContent(contentManager);
            backdrop.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public override IActive SetActive(bool active)
        {
            upgradeName.SetActive(active);
            upgradeDescription.SetActive(active);
            /*upgradeCost.SetActive(active);*/
            icon.SetActive(active);
            backdrop.SetActive(active);
            moreInfoDropdown.SetActive(active);
            dropdownBackdrop.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            upgradeDescription.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}
