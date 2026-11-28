using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generics
{
    internal class Program
    {
        public static void print<T>(T ob) {
          Console.WriteLine(string.Join(",",typeof(T).GetProperties().Select(p=>p.GetValue(ob))));
        }
        static void Main(string[] args)
        {
            g g1 = new g();
            print(g1);

            string[] g = new string[] { "lali", "kthnf" , "fgdf" };
            swapArr<string> names = new swapArr<string>(g);

            int[] arr=new int[] {1,2,3};
            swapArr<int> b = new swapArr<int>(arr);

            b.swap(0, 1);
            print(b);
        }
    }
}
