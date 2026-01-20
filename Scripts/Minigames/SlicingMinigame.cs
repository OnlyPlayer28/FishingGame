using Core;
using Core.Audio;
using Core.Cameras;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.InventoryManagement;
using Core.Particles;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core.Components;
using Fishing.Scripts.Crafting;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Minigames
{
    public class SlicingMinigame : IMenu
    {
        private ItemSelectionBar itemSelectionBar;
        private List<Rect> cuttingRectangles;
        private Sprite currentIngredientBeingSliced;
        private List<CraftingRecipe> cuttableFoodRecipes;

        private int cursorSize = 4; // overrides the cursor size to be larger.
        private int cuttingRectWidth = 2;
        private int currentCuttingRectangle = -1;
        private bool isCuttingVertically = true;
        private int currentItemID;
        private float cuttingStartPosition;

        private List<ParticleEmmiter> guidingParticles;


        public SlicingMinigame(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            guidingParticles = new List<ParticleEmmiter>();
            cuttableFoodRecipes = FileWriter.ReadJson<List<CraftingRecipe>>(Game1.contentManager.RootDirectory + "/Data/Crafting/cuttableFoodCrafting.json");

            cuttingRectangles = new List<Rect>();

            currentIngredientBeingSliced = new Sprite(position + new Vector2(15), new Rectangle(), "Art/UI/UI", "", this.layer);

            itemSelectionBar = new ItemSelectionBar(position + new Vector2(0, size.Y + 4), "bar", layer - .001f, 5, 2, Tags.Cuttable, Game1.player.inventory,
                new Sprite(position, new Rectangle(56, 17, 12, 12), "Art/UI/UI", "", layer - .001f), Game1.contentManager, Game1.Font_Big, canvas, false);
            
            canvas.AddUIELement(itemSelectionBar);
            LoadContent(Game1.contentManager);

            itemSelectionBar.OnSelectionMadeEvent += OnItemSelected;
            InputManager.OnMouseDownEvent += OnMouseHold;
        }
        public List<CraftingRecipe> GetCraftingRecipes()=>this.cuttableFoodRecipes;
        private void OnItemSelected(Object o,ItemSelectionBarEventArgs e)
        {
            currentItemID = e.ID;

            SetCurrentItemSprite(currentItemID);
            SetupCuttingRectangles();

        }
        private Rectangle GetMouseRectWithMargin() => new Rectangle(InputManager.GetMouseRect().X, InputManager.GetMouseRect().Y, cursorSize, cursorSize);
        private void OnMouseHold(Object o, MouseInputEventArgs e)
        {
            int lastRect = currentCuttingRectangle;

            if (!isActive && e.mouseButton == MouseButton.Right) { return; }

            if (cuttingRectangles != null && currentCuttingRectangle != -1 && (isCuttingVertically ?
                cuttingRectangles[currentCuttingRectangle].position.Y + cuttingRectangles[currentCuttingRectangle].size.Y - 1 :
                cuttingRectangles[currentCuttingRectangle].position.X + cuttingRectangles[currentCuttingRectangle].size.X - 1)
                <= (isCuttingVertically ? InputManager.GetMousePosition().Y : InputManager.GetMousePosition().X))
            {
                AudioManager.PlayCue("cut");
                cuttingRectangles[currentCuttingRectangle] = null;
                guidingParticles[currentCuttingRectangle] = null;

            }
            if (cuttingRectangles != null && cuttingRectangles.Any(p => p != null && p.GetCollision().Intersects(GetMouseRectWithMargin())))
            {

                currentCuttingRectangle = cuttingRectangles.ToList().IndexOf(cuttingRectangles.Where(p => p != null && p.GetCollision().Intersects(GetMouseRectWithMargin())).First());
                if (lastRect == -1 && !new Rectangle((int)cuttingRectangles[currentCuttingRectangle].position.X, (int)cuttingRectangles[currentCuttingRectangle].position.Y, cuttingRectWidth, cuttingRectWidth).Intersects(GetMouseRectWithMargin()))
                {
                    //Failed cutting ->  wrong starting position (wrong end)
                    currentCuttingRectangle = -1;
                }
                if (lastRect != currentCuttingRectangle)
                {
                    isCuttingVertically = cuttingRectangles[currentCuttingRectangle].size.X == cuttingRectWidth ? true : false;
                    cuttingStartPosition = isCuttingVertically ? InputManager.GetMousePosition().Y : InputManager.GetMousePosition().X;
                    //Changed cutting rects
                }

            }
            else if (currentCuttingRectangle != -1 && (cuttingRectangles.All(p => p != null && !p.GetCollision().Intersects(GetMouseRectWithMargin()))))
            {
                //Failed cutting-> missed the cutting boundary
                AudioManager.PlayCue("cutting_failed");
                currentCuttingRectangle = -1;
            }
            if (currentCuttingRectangle != -1 && cuttingRectangles.All(p => p is null))
            {
                //Finished cutting
                CameraManager.GetCurrentCamera().SetShaking(true, .15f);
                GiveItemAfterCutting();
                currentIngredientBeingSliced.setPosition(new Vector2(200));
                currentCuttingRectangle = -1;
            }
            else if (currentCuttingRectangle != -1 && cuttingRectangles[currentCuttingRectangle] == null)
            {
                currentCuttingRectangle = -1;
            }
        }
        public override IActive SetActive(bool active)
        {
            itemSelectionBar.SetActive(active);
            currentIngredientBeingSliced.SetActive(active);
            cuttingRectangles?.ForEach(p=>p?.SetActive(active));

            return base.SetActive(active);
        }
        private void GiveItemAfterCutting()
        {
            if (Game1.player.inventory.GetItemAmount(currentItemID) >= 1)
            {
                cuttableFoodRecipes.Find(p => p.input.Exists(l => l.ID == currentItemID)).Craft(Game1.player.inventory);
            }
        }
        private int CalculateNumberOfCuttingRects(int numberOfPixels) => numberOfPixels % 2 == 0 ? ((numberOfPixels - 2) / 4) : ((numberOfPixels - 1) / 4);
        private int GetCurrentItemSizeOrientated(bool isWider) => isWider ? (int)currentIngredientBeingSliced.size.X : (int)currentIngredientBeingSliced.size.Y;
        private void SetCurrentItemSprite(int ID)
        {
            currentIngredientBeingSliced = Game1.GetItem(currentItemID).sprite;
            currentIngredientBeingSliced.layer =layer- 0.00001f;
            currentIngredientBeingSliced.SetScale(2);
            currentIngredientBeingSliced.setPosition(position + (size / 2)-(currentIngredientBeingSliced.size/2*currentIngredientBeingSliced.scale));

            currentIngredientBeingSliced.LoadContent(Game1.contentManager);
        }
        private void SetupGuidingParticles(bool isWider)
        {
            float effectLength = (isWider ? currentIngredientBeingSliced.size.Y : currentIngredientBeingSliced.size.X)/5.5f;
            guidingParticles.Add(new ParticleEmmiter(new Particle(new Sprite(Vector2.Zero, LineTool.pointTexture, layer: layer - .0011f).SetScale(2).SetTransparency(.5f)), Helper.GetRectFromVector2(cuttingRectangles.Last().position, Vector2.One), Game1.contentManager, 1));
            guidingParticles.Last().particleTemplate.sprite.AddEffect(new Move(new Vector2(isWider ? 0 : 1, isWider ? 1 : 0), effectLength, guidingParticles.Last().particleTemplate.sprite, 10));
            guidingParticles.Last().particleTemplate.sprite.AddEffect(new Fade(.1f, guidingParticles.Last().particleTemplate.sprite, effectLength-.1f));
            guidingParticles.Last().Start();
        }
        private void SetupCuttingRectangles()
        {
            cuttingRectangles = new List<Rect>();
            guidingParticles = new List<ParticleEmmiter>();

            bool isWider = currentIngredientBeingSliced.size.X > currentIngredientBeingSliced.size.Y ? true : false;
            int numberOfRects = CalculateNumberOfCuttingRects(GetCurrentItemSizeOrientated(isWider));
            int stepSize = GetCurrentItemSizeOrientated(isWider) % 2 == 0 ? 4:5;
            Vector2 startingPos = currentIngredientBeingSliced.position + new Vector2(isWider?stepSize:0,isWider?0:stepSize);

            for (int i = 0; i < numberOfRects ; i++)
            {

                cuttingRectangles.Add(new Rect(
                    startingPos + new Vector2(isWider? (i * stepSize * currentIngredientBeingSliced.scale):0,isWider?0: (i * stepSize * currentIngredientBeingSliced.scale)),
                    new Vector2(isWider?cuttingRectWidth: currentIngredientBeingSliced.size.X * currentIngredientBeingSliced.scale,isWider? currentIngredientBeingSliced.size.Y * currentIngredientBeingSliced.scale:cuttingRectWidth),
                Color.Red, true,layer-.001f));
                SetupGuidingParticles(isWider);
            }

        }

        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            guidingParticles.ForEach(p=>p?.Update(gameTime));
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (isActive)
            {
                guidingParticles.ForEach(p => p?.Draw(spriteBatch));
                currentIngredientBeingSliced.Draw(spriteBatch);
                    foreach (var item in cuttingRectangles)
                    {
                        item?.Draw(spriteBatch);
                    }
            }
        }
        public override void LoadContent(ContentManager contentManager)
        {
            currentIngredientBeingSliced.LoadContent(contentManager);

        }
    }
}

