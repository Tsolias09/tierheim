using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tier
{
    public class Katze : Tier
    {
        public override void LautGeben()
        {
            Console.WriteLine("Miau!");
        }
    }
}
