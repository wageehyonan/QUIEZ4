using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quez_Linq_And_Advanced
{
    public class Hellper<T>
    {
        public static void  swap(ref T x, ref T y)
        {
            T temp = x;
            x=y; 
            y=temp;

        }
    }
}
