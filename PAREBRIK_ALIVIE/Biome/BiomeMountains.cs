using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Biome
{
    public class BiomeMountains : Biome
    {
        public BiomeMountains()
        {
            Random random = new Random();
            int i = random.Next(30, 50 + 1);
            size = i * i;
        }
    }
}
