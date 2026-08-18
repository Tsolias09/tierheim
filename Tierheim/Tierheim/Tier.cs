using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tier
{
    public abstract class Tier
    {
        public string Name { get; set; }
        public int Alter { get; set; }

        public abstract void LautGeben();



    }
}