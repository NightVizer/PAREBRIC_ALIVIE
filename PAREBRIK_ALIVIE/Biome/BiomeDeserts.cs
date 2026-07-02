using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Biome
{
    public class BiomeDeserts : Biome
    {
        public BiomeDeserts()
        {
            {
                Random random = new Random();
                int i = random.Next(20, 40 + 1);
                size = i * i;
            }
        }

    }
}
