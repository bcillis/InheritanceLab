using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2Proj
{
    internal class LevitatedMonster : Monster
    {
        public double Hight; // Assuming you have this property

        public override void Draw()
        {
            DrawMonster();
            DrawHeight(Hight);
            DrawShadow();
        }

        public void DrawHeight(double height)
        {
            for (int i = 0; i < height; i++)
            {
                Console.WriteLine(" ");
            }
        }

        public override string ToString()
        {
            return "''''''''''''''''''''''''''''''''''''''''''''''''''\n" +
                   $"{Name} \n" +
                   "''''''''''''''''''''''''''''''''''''''''''''''''''";
        }
    }
}
