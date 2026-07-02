using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Items
{
    public class ClassFood : ClassItems
    {
        public int buyPrice = 0;
        public int sellPrice = 0;
        public int restoreHealth = 0;
        public ClassFood(double Id, int buyPrice, int sellPrice, int restoreHealth, bool Stackable, string Description)
        {
            this.Id = Id;
            this.buyPrice = buyPrice;
            this.sellPrice = sellPrice;
            this.restoreHealth = restoreHealth;
            this.Stackable = Stackable;
            this.Description = Description;
        }
    }
}
