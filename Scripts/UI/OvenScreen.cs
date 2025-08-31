using Core;
using Core.Animations;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core.Components;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public enum OvenState
    {
        None,
        Cooking,
        WaitingToBeOpened,
        Burning
    }
    internal class OvenScreen : IMenu
    {
        private Inventory ovenInventory;
        private OvenState currentOvenState;

        private Image ovenBackdrop;
        private Button startCookingButton;
        private ItemSelectionBar itemSelectionBar;
        public OvenScreen(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            ovenInventory = new Inventory();

            itemSelectionBar = new ItemSelectionBar(position + new Vector2(0, size.Y + 4), "bar", layer - .001f, 5, 2, Tags.Cuttable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_24, canvas, false);
            ovenBackdrop =new Image( new Rect(position, size, ReferenceHolder.DarkGray, ReferenceHolder.LightGray, layer),isActive:false);
            startCookingButton = new Button(new Sprite(position, new Rectangle(116, 24, 12, 12), "Art/UI/UI", "startCookingButton", layer: layer - .0001f, animations: new Animation("click", 6, new Rectangle(116, 24, 12, 12), new Rectangle(116, 36, 12, 12))),false,"click");
            startCookingButton.buttonSprite.StopAllAnimation();

            startCookingButton.OnButtonClickEvent += OnButtonClick;
            itemSelectionBar.OnSelectionMadeEvent += OnItemSelectionBarClicked;

            canvas.AddClickableElement(startCookingButton);
            canvas.AddUIELement(ovenBackdrop);
            canvas.AddUIELement(itemSelectionBar);
        }
        public override IActive SetActive(bool active)
        {
            itemSelectionBar.SetActive(active);
            ovenBackdrop.SetActive(active);
            startCookingButton.SetActive(active);
            return base.SetActive(active);
        }
        private void OnItemSelectionBarClicked(Object o,ItemSelectionBarEventArgs e)
        {

        }
        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "startCookingButton")
            {
                startCookingButton.buttonSprite.PlayAnimation("click", false);
            }
        }
    }
}
