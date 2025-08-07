using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Conversor.Classes
{
    public static class ConversorOctal
    {
        public static string DecToOct(string input)
        {
            if (Regex.IsMatch(input.ToUpper(), @"[A-Z]") || input == "")
            {
                Console.WriteLine("Sua entrada não é um número decimal! \n");
                return "0";
            }
            int num = int.Parse(input);
            string oct = "";
            while (num > 0)
            {
                oct = num % 8 + oct;
                num /= 8;
            }
            Console.WriteLine($"Seu número em octal: {oct} \n");
            return oct;
        }

        public static int OctToDec(string octal)
        {
            if (Regex.IsMatch(octal.ToUpper(), @"[A-Z]|[8-9]") || octal == "")
            {
                Console.WriteLine("Sua entrada não é um número octal!");
                return 0;
            }
            int num = 0;
            int power = octal.Length - 1;
            for (int i = 0; i < octal.Length; i++)
            {
                num += int.Parse(octal[i].ToString()) * (int)Math.Pow(8, power);
                power--;
            }
            Console.WriteLine($"Seu número em decimal: {num} \n");
            return num;
        }
    }
}
