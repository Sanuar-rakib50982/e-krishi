using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_krishi.Models
{
    class Market
    {
        public int Id { get; set; }
        public string Phone { get; set; } 
        public string CropName { get; set; }
        public int Quantity { get; set; }
        public decimal SellingPricePerKg { get; set; }
        public string BuyerName { get; set; }
        public decimal TotalEarning => Quantity * SellingPricePerKg;
    }
}
