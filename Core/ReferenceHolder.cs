using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Core
{
    public class ReferenceHolder
    {
        public static readonly Random random = new Random();
        public static Color Red { get; private set; }= new Color(165, 48, 48);
        public static Color Green { get; private set; } =new Color(117, 167, 67);
        public static Color DarkBrown { get; private set; }= new Color(84, 36, 36);
        public static Color Brown { get; private set; } = new Color(120, 54, 42);
        public static Color Gold { get; private set; } = new Color(230, 141, 62);
    }
}
