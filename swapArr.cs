using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generics
{
    internal class swapArr<T>
    {
        T[] arr=new T[3];
        public swapArr(T []arr)
        {
            for (int i = 0; i < 3; i++)
            {
                arr[i] = arr[i];  
            }
        }
     
        public void swap(int i1,int i2)
        {
            if (i1 > 2 || i2 > 2)
            {
                Console.WriteLine("חריגה");
                return;
                T a = arr[i1];
                arr[i1] = arr[i2];
                arr[i2] = a;
            }
        }
    }
}
