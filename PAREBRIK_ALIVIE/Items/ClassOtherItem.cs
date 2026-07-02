using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Items
{
    public class ClassOtherItem : ClassItems
    {
        public int buyPrice = 0;
        public int sellPrice = 0;
        public ClassOtherItem(double Id, int buyPrice, int sellPrice, string Description, bool Stackable)
        {
            this.Id = Id;
            this.buyPrice = buyPrice;
            this.sellPrice = sellPrice;
            this.Description = Description;
            this.Stackable = Stackable;

            this.Description = WrapText(this.Description, 38);
            this.Description = AddAdvancedDescription(this.Description);
        }
        public string AddAdvancedDescription(string inputText)
        {
            inputText += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice}";

            return inputText;
        }
    }
}
