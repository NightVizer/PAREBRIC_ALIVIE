using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Items
{
    public class ClassWeapon : ClassItems
    {
        public int strenght = 0;
        public int degreeOfDurability = 0;
        public int buyPrice = 0;
        public int sellPrice = 0;
        public int Durability { get; set; } = 100;
        public string NotFullDescription { get; set; } = "";
        public ClassWeapon(double Id, int strenght, int durability, int buyPrice, int sellPrice, string Description, bool Stackable)
        {
            this.Id = Id;
            this.strenght = strenght;
            this.degreeOfDurability = durability;
            this.buyPrice = buyPrice;
            this.sellPrice = sellPrice;
            this.Description = Description;
            this.Stackable = Stackable;

            NotFullDescription = WrapText(this.Description, 40);
            this.Description = NotFullDescription;
            this.Description = AddAdvancedDescription(this.Description);
        }

        public bool Destroy(ref string resultText)
        {
            if (Durability <= 0) 
            {
                resultText += $"\nВаше оружие сломалось!";
                return true; 
            }

            return false;
        }
        public string AddAdvancedDescription(string inputText)
        {
            inputText += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nСила: {strenght} \nПрочность: {degreeOfDurability}; Состояние предмета: {Durability}%";

            return inputText;
        }
        public int GetRandomAttack()
        {
            Random random = new Random();
            if (strenght < 2+1) { return strenght + random.Next(0, 1 + 1); }
            else if(strenght < 4+1) { return strenght + random.Next(-1, 1+1);}
            else if (strenght < 8+1){return strenght + random.Next(-3, 3 + 1);}
            else if (strenght < 20 + 1){return strenght + random.Next(-5, 5 + 1);}
            return 0;
        }
        public bool TryBreakThing(ref string resultText)
        {
            Description = NotFullDescription;

            Random random = new Random();
            if (random.Next(1, degreeOfDurability + 1) == 1)
            {
                Durability -= 5;
                Description += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nСила: {strenght} \nПрочность: {degreeOfDurability}; Состояние предмета: {Durability}%";
                return Destroy(ref resultText);
            }
            else
            {
                Description += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nСила: {strenght} \nПрочность: {degreeOfDurability}; Состояние предмета: {Durability}%";
                return Destroy(ref resultText);
            }
        }
    }
}
