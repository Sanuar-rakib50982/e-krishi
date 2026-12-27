using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_krishi.Models
{
    public class Crop
    {

        public int CropID { get; set; }
        public string FarmerPhone { get; set; }
        public string CropName { get; set; }
        public string Season { get; set; }
        public double LandArea { get; set; }
        public string SeedType { get; set; }
        public string CultivationTips { get; set; }
        public double EstimatedYield { get; set; }
        public double EstimatedCost { get; set; }
        public DateTime EntryDate { get; set; }
    }
    }
