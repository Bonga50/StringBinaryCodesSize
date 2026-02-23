using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace StringBinaryCodesSize
{
    internal class binarySizeStrings
    {
        public bool HasAllCodes(string s, int k)
        {
            bool hasLength = false;

            int currentNum = 0;
            string binaryFormat = "";
            int counter = 0;

            while (!hasLength) {
                int remainder = currentNum % 2;
                
                if (remainder == 0)
                {
                    binaryFormat = binaryFormat + '0';
                }
                else
                {
                    binaryFormat = binaryFormat + '1';
                }
                currentNum=currentNum-remainder;
                currentNum = currentNum / 2;

                if (binaryFormat.Count() > k)
                {
                    hasLength = true;
                    break;
                }

                if (currentNum == 0)
                {
                    counter++;
                    if (binaryFormat.Count()<k) {
                        int neededZeros = k-binaryFormat.Count();
                        var repeatedZeros = new string('0', neededZeros);
                        binaryFormat = repeatedZeros+binaryFormat;
                    }

                    if (s.Contains(binaryFormat)) {
                        binaryFormat = "";
                        currentNum=counter;
                        continue;
                    }
                    else
                    {
                        return false;
                    }

                }

                
            }

            return true;

        }

        public bool HasAllCodesV2(string s, int k)
        {
            bool hasLength = false;

            int currentNum = 0;
            string binaryFormat = new string('0', k);
            string newBin;

            int counter = 0;

            while (!hasLength)
            {
           

                for (int i = binaryFormat.Length; i > 0; i--)
                {
                    if (binaryFormat[i-1] == '0')
                    {
                        string part1 = binaryFormat.Substring(0, i-1);
                        string part3= "";
                        if(i-1 != k - 1)
                        {
                            part3 = new string('0', k - i);
                        }

                        string fullBin = part1 + "1" + part3;
                        binaryFormat = fullBin;
                        break;
                    }

                }


                if (!s.Contains(binaryFormat)) { return false; }

                if (!binaryFormat.Contains('0')) {
                    hasLength=true;
                }



            }

            return true;

        }


        public bool HasAllCodesV3(string s, int k)
        {
            bool hasLength = false;

            int currentNum = 0;
            string binaryFormat = new string('1', k);
            string newBin;

            int counter = 0;

            while (!hasLength)
            {
                if (!s.Contains(binaryFormat)) { return false; }

                for (int i = binaryFormat.Length; i > 0; i--)
                {
                    if (binaryFormat[i - 1] == '1')
                    {
                        string part1 = binaryFormat.Substring(0, i - 1);
                        string part3 = "";
                        if (i - 1 != k - 1)
                        {
                            part3 = new string('1', k - i);
                        }

                        string fullBin = part1 + "0" + part3;
                        binaryFormat = fullBin;
                        break;
                    }

                }


                if (!s.Contains(binaryFormat)) { return false; }

                if (!binaryFormat.Contains('1'))
                {
                    hasLength = true;
                }
            }

            return true;

        }

        public bool HasAllCodesV4(string s, int k)
        {
            HashSet<string> set = new HashSet<string>();

            double maxSize = Math.Pow(2,k);

            for (int i = s.Length-1; i >= k-1; i--)
            {
                set.Add(s.Substring(i - k+1, k));
            }

            return set.Count == maxSize;

        }
    }
}
