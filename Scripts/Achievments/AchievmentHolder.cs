using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Achievments
{
    public struct BigSpender : IAchievment
    {
        public Rectangle iconBound { get; set; } = new Rectangle(24, 96, 9, 8);
        public string iconPath { get; set; } = "Art/UI/UI";
        public string achievmentName { get; set; } = "BigSpender";
        public string achievmentDescription { get; set; } = "BigSpenderDescription";
        public  bool isHidden { get; set; } = false;
        public BigSpender()
        {

        }
    }
    public struct FishyBusiness : IAchievment
    {
        public Rectangle iconBound { get; set; } = new Rectangle(24, 96, 9, 8);
        public string iconPath { get; set; } = "Art/UI/UI";
        public string achievmentName { get; set; } = "FishyBusiness";
        public string achievmentDescription { get; set; } = "FishyBusinessDescription";
        public  bool isHidden { get; set; } = false;
        public FishyBusiness()
        {

        }
    }
    public struct MasterAngler : IAchievment
    {
        public Rectangle iconBound { get; set; } = new Rectangle(24, 96, 9, 8);
        public string iconPath { get; set; } = "Art/UI/UI";
        public string achievmentName { get; set; } = "MasterAngler";
        public string achievmentDescription { get; set; } = "MasterAnglerDescription";
        public bool isHidden { get; set; } = false;
        public MasterAngler()
        {

        }
    }
    public struct IDontNeedTips : IAchievment
    {
        public Rectangle iconBound { get; set; } = new Rectangle(24, 96, 9, 8);
        public string iconPath { get; set; } = "Art/UI/UI";
        public string achievmentName { get; set; } = "IDontNeedTips";
        public string achievmentDescription { get; set; } = "IDontNeedTipsDescription";
        public bool isHidden { get; set; } = false;
        public IDontNeedTips()
        {

        }
    }
}
