using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace PracticeOnOOPs1
{
    internal class voidnonviod
    {//Void method and non-void method
        /* Void method doesn't return any value, it just print the value
        Non void method return the certaing result and the return result also in retun datatype value only*/

        //Program start5s here and we are writing Non-void method

        //Access modifier return type methodname();
        public int add(int x, int y)
        {
            int z = x + y;
            return z;
        }
        public string name(string fname, string lname)
        {
            string fullname = string.Concat(fname, lname);
            return fullname;
        }
        public double mul(int x, int y)
        {
            int m = x * y;
            return m;
        }

        public bool isvalid(int x, int y)
        {
            if (x == y)
                return true;
            else
                return false;
        }

        public void sample()
        {
            Console.WriteLine("this is a void method it doesnot return any value");
        }
    }
}
