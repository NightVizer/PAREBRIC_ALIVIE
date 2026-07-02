using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Interfaces
{
    public interface IGeneralParametersOfTheItems
    {
        double Id { get; set; }
        bool Stackable {  get; set; }
        string Description { get; set; }
    }
}
