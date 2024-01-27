using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2Proj
{
    internal class ConfusedMonster : Monster
    {
        public override void DrawMonster(string prefix = "", string suffix = "")
        {
            Console.WriteLine(prefix + "???????????" + suffix);
            Console.WriteLine(prefix + "?  \\     /?" + suffix);
            Console.WriteLine(prefix + "?   .---.?" + suffix);
            Console.WriteLine(prefix + "?  |o   o|?" + suffix);
            Console.WriteLine(prefix + "?  | \\_/ |?" + suffix);
            Console.WriteLine(prefix + "???????????" + suffix);

        }

        public override string ToString()
        {
            return "''''''''''''''''''''''''''''''''''''''''''''''''''\n" +
                   $"{Name} \n" +
                   "''''''''''''''''''''''''''''''''''''''''''''''''''";
        }
    }
}
