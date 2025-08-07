using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Conversor.Classes
{
    public static class ConversorBinario
    {
        public static string DecToBin(string input)
        {
            if (Regex.IsMatch(input.ToUpper(), @"[A-Z]") || input == "") 
            { 
                Console.WriteLine("Sua entrada não é um número decimal!\n"); 
                return "0"; 
            }

            string bin = "";
            int num = int.Parse(input);
            while (num > 0)
            {
                bin = num % 2 + bin;
                num /= 2;
            }
            Console.WriteLine($"Seu número em binário: {bin}\n");
            return bin;
        }

        public static int BinToDec(string binario)
        {
            if (Regex.IsMatch(binario.ToUpper(), @"[A-Z]|[2-9]") || binario == "")
            {
                Console.WriteLine("Sua entrada não é um número binário!\n");
                return 0;
            }
            int num = 0;
            int power = binario.Length - 1;
            for (int i = 0; i < binario.Length; i++)
            {
                num += int.Parse(binario[i].ToString()) * (int)Math.Pow(2, power);
                power--;
            }
            Console.WriteLine($"Seu número em decimal: {num}\n");
            return num;
        }
    }
}
