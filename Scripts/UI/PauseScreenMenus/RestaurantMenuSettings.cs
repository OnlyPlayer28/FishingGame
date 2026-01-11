using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Restaurant;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI.PauseScreenMenus
{
    internal class RestaurantMenuSettings : IMenu
    {
        private Image[] dividingLines;
        private DishHolder[] dishes = new DishHolder[6];
        
        private MenuItemSelectionScreen itemSelectionScreen { get; set; }
        private int selectionScreenOpenedByID { get; set; } 
        public RestaurantMenuSettings(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            itemSelectionScreen = new MenuItemSelectionScreen(position, size, layer - .000009f, canvas, "selectionScreen");
            dividingLines = new Image[]
            {
                new Image(new Rect(position+new Vector2(size.X/2,0),new Vector2(1,size.Y-11),Helper.HexToRgb("#a06f51"),layer:layer-.000001f),true,false),
                new Image(new Rect(position+new Vector2(0,(size.Y-10)/3),new Vector2(size.X,1),Helper.HexToRgb("#a06f51"),layer:layer-.000001f),true,false),
                new Image(new Rect(position+new Vector2(0,2*(size.Y-11)/3),new Vector2(size.X,1),Helper.HexToRgb("#a06f51"),layer:layer-.000001f),true,false),
            };
            for (int i = 0; i < dishes.Length; i++)
            {
                dishes[i] = new DishHolder( new Vector2(position.X + (i % 2 == 1 ? 56 : 0), position.Y + 34 * (int)Math.Round((float)(i / 2), MidpointRounding.ToZero)), new Vector2(53, 32), layer-.0000001f,canvas,i.ToString());
                dishes[i].openItemSelectionScreenAction = () => itemSelectionScreen.SetActive(true);
                dishes[i].OnItemSelectionScreenOpenedEvent += OnSelectionScreenSelected;
            }
            
            for (int i = 0; i < Game1.player.restaurantManager.currentRestaurantMenu.menuItems.Count; i++)
            {
                dishes[i].SetMenuItem(Game1.player.restaurantManager.currentRestaurantMenu.menuItems[i]);
            }

           foreach (var item in dividingLines)
           {
                canvas.AddUIELement(item);
           }


            itemSelectionScreen.OnItemChooseEvent += OnMenuItemSelectionMade;
            itemSelectionScreen.OnSetActiveEvent += OnSelectionScreenTurnedOn;
            SaveManager.OnSaveFileLoadedEvent += OnSaveFileLoaded;
        }

        private void OnButtonCLick(Object o,ButtonEventArgs e)
        {
            if (!isActive) {  return; }

        }
        private void OnSelectionScreenTurnedOn(Object o,SelectScreenActiveEventArgs e)
        {

        }
        private void OnSelectionScreenSelected(Object o,EventArgs e)
        {
            selectionScreenOpenedByID =Convert.ToInt16( ((DishHolder)o).name);
        }

        public void OnMenuItemSelectionMade(Object o, MenuItemSelectionEventArgs e)
        {
            if(dishes.Any(p=> p.GetCurrentItemID()==e.ID))
            {
                AudioManager.PlayCue("error");
            }else
            {
                if (dishes[selectionScreenOpenedByID].currentMenuItem != null)
                {
                    Game1.player.restaurantManager.currentRestaurantMenu.RemoveMenuItem(dishes[selectionScreenOpenedByID].currentMenuItem.Value.ID);
                }
                Game1.player.restaurantManager.currentRestaurantMenu.AddMenuItem(e.ID);
                dishes[selectionScreenOpenedByID].SetMenuItem(new MenuItem(e.ID));
                AudioManager.PlayCue("success");
            }
        }
        private void OnSaveFileLoaded(Object o,SaveFileEventArgs e)
        {
            foreach (var item in dishes)
            {
                item.RemoveDish();
            }
            for (int i = 0; i < Game1.player.restaurantManager.currentRestaurantMenu.menuItems.Count; i++)
            {
                System.Diagnostics.Debug.WriteLine(Game1.player.restaurantManager.currentRestaurantMenu.menuItems[i].ID);
                dishes[i].SetMenuItem(Game1.player.restaurantManager.currentRestaurantMenu.menuItems[i]);
            }
        }
        public override IActive SetActive(bool active)
        {
            if (active)
            {
                for (int i = 0; i < Game1.player.restaurantManager.currentRestaurantMenu.menuItems.Count; i++)
                {
                    dishes[i].SetMenuItem(Game1.player.restaurantManager.currentRestaurantMenu.menuItems[i]);
                }
            }
            foreach (var item in dividingLines)
            {
                item.SetActive(active);
            }
            foreach (var item in dishes)
            {
                item.SetActive(active);
            }
            foreach (var item in dishes)
            {
                item.SetActive(active);
            }

            if (!active) { itemSelectionScreen.SetActive(false); }
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {

            base.Draw(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            itemSelectionScreen.Update(gameTime);
            foreach (var item in dishes)
            {
                item.Update(gameTime);
            }
            base.Update(gameTime);
        }
    }
}
