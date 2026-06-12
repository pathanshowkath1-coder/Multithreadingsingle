using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Multithreadingsingle
{

    class myclass
    {
        internal void mymethod()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(" method is "+i);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            ThreadStart tstart=new ThreadStart(obj.mymethod);
            Thread thr1 = new Thread(tstart);
            thr1.Start();
            Thread thr2 = new Thread(tstart); 
            thr2.Start();
        }
    }
}
