using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Achievments
{
    public interface IAchievment
    {
        public  Rectangle iconBound { get; set; }
        public   string iconPath { get; set; }
        public   string achievmentName { get; set; }
        public   string achievmentDescription { get; set; }
        public   bool isHidden { get; set; }
    }
}
