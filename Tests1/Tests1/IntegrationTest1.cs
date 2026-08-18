using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tierheim
{
    public abstract class Tier
    {
        public abstract LautGeben();
    }

    public class Hund : Tier
    {
        public override LautGeben()
        {
            Console.WriteLine("Wuff!");
        }
    }
}
