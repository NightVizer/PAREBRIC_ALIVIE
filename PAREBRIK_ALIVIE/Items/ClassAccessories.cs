using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Items
{
    public class ClassAccessories : ClassItems
    {
        public int fortune = 0;
        public int buyPrice = 0;
        public int sellPrice = 0;
        public string NotFullDescription { get; set; } = "";
        public ClassAccessories(double Id, int fortune, int buyPrice, int sellPrice, string Description, bool Stackable)
        {
            this.Id = Id;
            this.fortune = fortune;
            this.buyPrice = buyPrice;
            this.sellPrice = sellPrice;
            this.Description = Description;
            this.Stackable = Stackable;

            NotFullDescription = WrapText(this.Description, 38);
            this.Description = NotFullDescription;
            this.Description = AddAdvancedDescription(this.Description);
        }
        public string AddAdvancedDescription(string inputText)
        {
            inputText += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nУдача: {fortune}";

            return inputText;
        }
    }
}
