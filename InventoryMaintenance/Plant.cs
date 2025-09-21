using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMaintenance
{
    // This Plant class demonstrates inheritance by extending the InvItem base class,
    // inheriting its properties (ItemNo, Description, Price) and methods, while adding
    // its own specific property (Size) and overriding the GetDisplayText method
    public class Plant : InvItem
    {
        public string Size { get; set; }

        public Plant() { }
        public Plant(int itemNo, string description, decimal price, string size)
            : base(itemNo, description, price)
        {
            Size = size;
        }
        // Krish Sah
        public override string GetDisplayText()
        {
            return $"{ItemNo} {Size} {Description} ({Price:c})";
        }

    }
}
