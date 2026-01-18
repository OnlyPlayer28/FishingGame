using Core.Components;
using Core.InventoryManagement;
using Microsoft.Xna;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public struct Gradient
    {
        public Color[] colors { get;private set; }
        public Gradient(Color[] colors)
        {
            this.colors = colors;
        }
        public Color GetColor(int index) => colors[index];
        public Color BlendColors(int index1,int index2,float blendValue) => Helper.Blend(colors[index1], colors[index2],blendValue);
    }
    public enum HexValues
    {
        A=10,
        B=11, 
        C=12, 
        D=13, 
        E=14, 
        F=15
    }
    public static class Helper
    {
        //remove Game1 reference
        #region OUTDATED
        /*public static Vector2 GetAnchorPosition(AnchorPoint anchorPoint)
        {
            Vector2 positon = Vector2.Zero;
            switch (anchorPoint)
            {
                case AnchorPoint.TopLeft:
                    positon = Vector2.Zero;
                    break;
                case AnchorPoint.Top:
                    positon = new Vector2(Game1.defaultResolution.X / 2, 0);
                    break;
                case AnchorPoint.TopRight:
                    positon = new Vector2(Game1.defaultResolution.X , 0);
                    break;
                case AnchorPoint.Right:
                    positon = new Vector2(0,Game1.defaultResolution.Y/2);
                    break;
                case AnchorPoint.Centered:
                    positon = new Vector2(Game1.defaultResolution.X/2, Game1.defaultResolution.Y / 2);
                    break;
                case AnchorPoint.Left:
                    positon = new Vector2(Game1.defaultResolution.X, Game1.defaultResolution.Y/2 );
                    break;
                case AnchorPoint.BottomLeft:
                    positon = new Vector2(0, Game1.defaultResolution.Y);
                    break;
                case AnchorPoint.Bottom:
                    positon = new Vector2(Game1.defaultResolution.X/2, Game1.defaultResolution.Y );
                    break;
                case AnchorPoint.BottomRight:
                    positon = new Vector2(Game1.defaultResolution.X, Game1.defaultResolution.Y );
                    break;
                default:
                    
                    break;
            }

            return positon/Game1.UIScaleFactor;
        }*/

        /* public static float RotateTowards(Vector2 positionToRotateTowards,Vector2 objectToRotate)
         {

            Vector2 direction = positionToRotateTowards - objectToRotate;
             return (float)Math.Atan2(direction.Y,direction.X);

         }

         public static Vector2 ScreenToWorldSpace(in Vector2 vectorToConvert)
         {
             Matrix inverseMatrix = Matrix.Invert(Game1.WorldMatrix);
             return Vector2.Transform(vectorToConvert, inverseMatrix);
         }
         public static Vector2 WorldToScreenSpace(in Vector2 vectorToConvert)
         {
             Matrix inverseMatrix = Matrix.Invert(Game1.WorldMatrix);
             Vector2 cameraSpacePosition = Vector2.Transform(vectorToConvert,inverseMatrix);
             Viewport viewport = new Viewport(0,0,(int)Game1.defaultResolution.X,(int)Game1.defaultResolution.Y);
             return new Vector2((cameraSpacePosition.X + 1) * viewport.Width / 2, (cameraSpacePosition.Y + 1) * viewport.Height / 2);
         }
         public static Vector2 RotateVector(Vector2 direction, float degrees)
         {
             float radians = MathHelper.ToRadians(degrees);

             float cosTheta = (float)Math.Cos(radians);
             float sinTheta = (float)Math.Sin(radians);

             float newX = direction.X * cosTheta - direction.Y * sinTheta;
             float newY = direction.X * sinTheta + direction.Y * cosTheta;

             return new Vector2(newX, newY);
         }*/
        #endregion OUTDATED
        public static Vector2 MoveToward(Vector2 position, Vector2 positionToMoveTowards,float speed) 
        {
            Vector2 direction = positionToMoveTowards - position;
            direction.Normalize();
            return (float)(position - positionToMoveTowards).Length() <.25f? positionToMoveTowards:position+ (direction)*speed;
        }
        
        public static int HexToInt(string hex)
        {
            List<char> letters = hex.ToList();
            letters.Reverse();
            int total = 0;
            for (int i = 0; i < letters.Count; i++)
            {
                int number =0;
                if (Int16.TryParse(letters[i].ToString(), out short n))
                {
                    number = n;
                }
                else 
                {
                    number = (int)Enum.Parse(typeof(HexValues), letters[i].ToString().ToUpper());
                }
                number *= (int)Math.Pow(16, i);
                total += number;
            }
            return total;
        }
        public static Color HexToRgb(string hex)
        {

            if (hex.Contains('#'))
            {
                hex = hex.Replace('#',' ').Trim();
            }
            char[] hexSplit = hex.ToCharArray();

            int red = HexToInt(hexSplit[0].ToString() + hexSplit[1].ToString());
            int green = HexToInt(hexSplit[2].ToString() + hexSplit[3].ToString());
            int blue = HexToInt(hexSplit[4].ToString() + hexSplit[5].ToString());

            return new Color(red, green, blue);
        }
        /// <summary>
        ///  Converts a Vector2 position and size into a rectangle.
        /// </summary>
        /// <param name="position">Position of the rectangle</param>
        /// <param name="size""size">Size of the rectangle</param>
        /// <returns>A rectangle with the specified position and size.</returns>
        public static Rectangle GetRectFromVector2(Vector2 position,Vector2 size)
        {
            return new Rectangle((int)position.X,(int)position.Y,(int)size.X, (int)size.Y);
        }
        /// <summary>
        /// Returns a new size that fits into the defined area.The X and Y coordinates of <see cref="Vector2"/> are the same.
        /// </summary>
        /// <param name="size"></param>
        /// <param name="bounds"></param>
        /// <param name="canUpscale"></param>
        /// <param name="limitUpscaleSize"></param>
        /// <returns><see cref="Vector2"/></returns>
        public static Vector2 FitSizeIntoBounds(Vector2 size,Vector2 bounds,bool canUpscale = false,float limitUpscaleSize = 5)
        {
            float xOverBounds = size.X - bounds.X;
            float yOverBounds = size.Y - bounds.Y;

            Vector2 scaleCorrection = Vector2.One;
                
            scaleCorrection = new Vector2(bounds.X/ size.X);

            if(bounds.Y / size.Y<scaleCorrection.X)
            {
                scaleCorrection = new Vector2(bounds.Y / size.Y);
            }else 
            {
                scaleCorrection = new Vector2(scaleCorrection.X);
            }

            return (scaleCorrection.X > 1) ? canUpscale?scaleCorrection.X>limitUpscaleSize?new Vector2(limitUpscaleSize):scaleCorrection:Vector2.One : scaleCorrection;
        }
        public static Color MultiplyColors(Color color1,Color color2)
        {
            return new Color
                (
                    color1.R / 255f * color2.R/255f,
                    color1.G/255f*color2.G/255f,
                    color1.B/255f*color2.B/255f,
                    color1.A / 255f * color2.A / 255f
                );
        }
        public static Color GetRandomColor() => new Color(ReferenceHolder.random.Next(0, 256), ReferenceHolder.random.Next(0, 256), ReferenceHolder.random.Next(0, 256));
        public static Vector2 GetRandomPos(int minX, int minY, int maxX, int maxY) => new Vector2(ReferenceHolder.random.Next(minX, maxX), ReferenceHolder.random.Next(minY, maxY));

        public static Color Blend(Color color1,Color color2,float blendFactor)
        {
            float R = (color1.R * (1 - blendFactor)) + (color2.R*blendFactor);
            float G = (color1.G * (1 - blendFactor)) + (color2.G * blendFactor);
            float B = (color1.B * (1 - blendFactor)) + (color2.B * blendFactor);
            float A = (color1.A * (1 - blendFactor)) + (color2.A * blendFactor);
            return new Color((byte)R, (byte)G, (byte)B,(byte)A);
        }
        public static int GenerateRandomNumBasedOnRarity(params float[] rarities)
        {
            float sumOfPropabilities = rarities.Sum();

            float randomValue = ReferenceHolder.random.Next(0, (int)(sumOfPropabilities));

            int indexToReturn = -1;
            rarities = rarities.Order().ToArray();
            float currentRarity = 0;
            for (int i = 0; i < rarities.Length; i++)
            {
                currentRarity += rarities[i];
                if (currentRarity >= randomValue) { indexToReturn = i; break; }
            }
            return indexToReturn;

        }
        public static Vector2 GetCenteredPosition(Vector2 blockPosition,Vector2 objectSize,Vector2 blockSize)
        {
            return  blockPosition + new Vector2((blockSize.X-objectSize.X)/2,(blockSize.Y-objectSize.Y)/2);
        }
        public static float GetCenteredPosAlongXAxis(float objectSize, float blockSize, float blockXPos=0) => blockXPos + ((blockSize - objectSize) / 2);
    }
}
