using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinchronizationLessonC_
{
    internal class Counter
    {
        public static int counter = 0;
        public static object locker = new object();
    }
}
