using Core.InventoryManagement;
using Fishing.Scripts.Food;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class ReferenceHolder
    {
        public static readonly Random random = new Random();
        public static Color Red { get; private set; }= new Color(165, 48, 48);
        public static Color DarkRed { get; private set; } = new Color(117, 36, 56);
        public static Color Green { get; private set; } =new Color(117, 167, 67);
        public static Color DarkBrown { get; private set; }= new Color(84, 36, 36);
        public static Color Brown { get; private set; } = new Color(120, 54, 42);
        public static Color Gold { get; private set; } = new Color(230, 141, 62);
        public static Color DarkGray { get; private set; } = new Color(168, 181, 178);
        public static Color LightGray { get; private set; } = new Color(199, 207, 204);
        public static Color White { get; private set; } = new Color(235, 237, 233);
        public static Color DarkBlue { get; private set; } = new Color(23, 32, 56);
        public static Color DarkGreen { get; private set; } = new Color(70, 130, 50);
    }
}
