using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringBinaryCodesSize
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = "00110110";
            binarySizeStrings obj = new binarySizeStrings();
            Console.WriteLine(obj.HasAllCodesV4(s, 2));
            Console.Read();
        }
    }
}
