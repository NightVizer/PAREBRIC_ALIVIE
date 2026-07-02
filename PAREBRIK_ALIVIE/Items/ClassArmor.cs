using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Items
{
    public class ClassArmor : ClassItems
    {
        public int defense = 0;
        public int degreeOfDurability = 0;
        public int buyPrice = 0;
        public int sellPrice = 0;
        public int Durability { get; set; } = 100;
        public string NotFullDescription { get; set; } = "";
        public ClassArmor(double Id, int defense, int durability, int buyPrice, int sellPrice, string Description, bool Stackable)
        {
            this.Id = Id;
            this.defense = defense;
            this.degreeOfDurability = durability;
            this.buyPrice = buyPrice;
            this.sellPrice = sellPrice;
            this.Description = Description;
            this.Stackable = Stackable;

            NotFullDescription = WrapText(this.Description, 38);
            this.Description = NotFullDescription;
            this.Description = AddAdvancedDescription(this.Description);
        }
        public bool Destroy(ref string resultText)
        {
            if (Durability <= 0)
            {
                resultText += $"\nВаша броня сломалась!";
                return true;
            }

            return false;
        }
        public string AddAdvancedDescription(string inputText)
        {
            inputText += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nЗащита: {defense} \nПрочность: {degreeOfDurability}; Состояние предмета: {Durability}%";

            return inputText;
        }
        public bool TryBreakThing(ref string resultText)
        {
            Description = NotFullDescription;

            Random random = new Random();
            if (random.Next(1, degreeOfDurability + 1) == 1)
            {
                Durability -= 5;
                Description += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nЗащита: {defense} \nПрочность: {degreeOfDurability}; Состояние предмета: {Durability}%";
                return Destroy(ref resultText);
            }
            else
            {
                Description += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nЗащита: {defense} \nПрочность: {degreeOfDurability}; Состояние предмета: {Durability}%";
                return Destroy(ref resultText);
            }
        }
    }
}
