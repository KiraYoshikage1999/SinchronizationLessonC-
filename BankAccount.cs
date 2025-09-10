using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SinchronizationLessonC_
{
    public class BankAccount
    {
        public static int balance;
        public static object locker = new object();
    }
}
