using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260129_LINQDemo
{
    public static class Calc
    {
        public static int Sqr(this int number)
        {
            return number * number;
        }
    }
}
