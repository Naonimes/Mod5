using System;
using System.Collections.Generic;
using System.Text;

namespace Modul5_103022400061
{
    public class PemrosesData
    {
        public T NilaiTerbesar<T>(T t1, T t2, T t3) {

            dynamic a = t1;

            if (a < t2)
            {
                a = t2;

            } 
            if( a < t3){

                a = t3;

            } 
            return a;
        }
    }
}
