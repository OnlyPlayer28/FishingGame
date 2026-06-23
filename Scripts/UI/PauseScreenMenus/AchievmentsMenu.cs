using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Achievments;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI.PauseScreenMenus
{
    internal class AchievmentsMenu : IMenu
    {
        private int achievmentsInRow = 5;
        private int spacing = 2;

        private bool isHoveringOverAnyAchievment = false;
        
        public AchievmentsMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            int currentIndex = 0;
            int currentRow = 0;
            foreach (var item in Game1.player.achievments)
            {
                System.Diagnostics.Debug.WriteLine("added icon: "+item.Key.Name+" pos: "+ new Vector2((9 + spacing) * currentIndex, (8 + spacing) * currentRow));
                canvas.AddElement("AchievmentIcons", new Button(new Sprite(position+ new Vector2((9+spacing)*currentIndex,(8+spacing)*currentRow),item.Value.Item1.iconBound,item.Value.Item1.iconPath,item.Value.Item1.achievmentName,layer-.0001f).SetColor(Color.DarkGray),false,""));
                
                ((Button)canvas.GetGroupElements("AchievmentIcons").Last()).OnButtonMouseEnter += MouseEnter;
                ((Button)canvas.GetGroupElements("AchievmentIcons").Last()).OnButtonMouseLeave += MouseLeave;
                
                if(currentIndex == achievmentsInRow-1) { currentRow++; }
                currentIndex++;
            }

            canvas.AddElement("AchievmentsInfoBox", new Image(new Rect(new Vector2(0),new Vector2(60,18),ReferenceHolder.DarkBrown,true, layer - .001f).SetFillColor(ReferenceHolder.Brown),false,false));
            canvas.AddElement("AchievmentsInfoBox", new Text(Vector2.Zero, "", Color.Wheat, Game1.Font_Big, "nameAchievment", layer - .001f));
            canvas.AddElement("AchievmentsInfoBox", new Text(Vector2.Zero, "", Color.Wheat, Game1.Font_Small, "descriptionAchievment", layer - .001f));
            Game1.player.OnAchievmentUpdatedEvent += OnAchievmentUpdated;
        }
        public override IActive SetActive(bool active)
        {
            canvas.SetGroupElementsActive("AchievmentIcons", active);
            canvas.SetGroupElementsActive("AchievmentsInfoBox", false);
            return base.SetActive(active);
        }
        private void OnAchievmentUpdated(Object o,AchievmentEventArgs e)
        {

            if(e.achievment is null)
            {
                foreach (Button icon in canvas.GetGroupElements("AchievmentIcons"))
                {
                    icon.OverrideAndSetNewOriginalColor(Color.DarkGray);
                }
            }
            else
            {
                ((Button)canvas.GetGroupElements("AchievmentIcons").First(p => ((Button)p).name == e.achievment.achievmentName)).OverrideAndSetNewOriginalColor(Color.White);
            }
        }
        public void MouseEnter(Object o, ButtonEventArgs e) => SetupInfoBox(e.buttonRef.name);
        public void MouseLeave(Object o, ButtonEventArgs e) {canvas.SetGroupElementsActive("AchievmentsInfoBox", false); isHoveringOverAnyAchievment = false;}
        public void SetupInfoBox(string name)
        {
            canvas.SetGroupElementsActive("AchievmentsInfoBox", true);
            (canvas.GetGroupElements("AchievmentsInfoBox").First(p=>p is Text && (p as Text).name == "nameAchievment") as Text).text = Game1.GetLocalizedText(name);
            (canvas.GetGroupElements("AchievmentsInfoBox").First(p => p is Text && (p as Text).name == "descriptionAchievment") as Text).text = "\n"+Game1.GetLocalizedText(name+"Description");
            ((canvas.GetGroupElements("AchievmentsInfoBox").First(p => p is Image) as Image).objectToDraw as Rect).SetSize(new Vector2(Game1.GetLocalizedTextLength(name+"Description"), 18));
            isHoveringOverAnyAchievment = true;
        }
        public override void Update(GameTime gameTime)
        {
            if (isHoveringOverAnyAchievment)
            {
                foreach (var item in canvas.GetGroupElements("AchievmentsInfoBox"))
                {
                    if (item is not Text)
                    {
                        (item as IPosition).position = InputManager.GetMousePosition();
                    }
                    else
                    {
                        (item as Text).setPosition(InputManager.GetMousePosition()+new Vector2(1));
                    }
                }
            }
            base.Update(gameTime);
        }
    }
}
