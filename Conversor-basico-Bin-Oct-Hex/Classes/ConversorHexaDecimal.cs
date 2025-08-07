using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Conversor.Classes
{
    public static class ConversorHexaDecimal
    {
        public static string DecToHex(string input)
        {
            if (Regex.IsMatch(input.ToUpper(), @"[A-Z]") || input == "")
            {
                Console.WriteLine("Sua entrada não é um número decimal! \n");
                return "0";
            }
            int num = int.Parse(input);
            string hex = "";
            while (num > 0)
            {
                int val = num % 16;
                hex = val switch
                {
                    10 => "A" + hex,
                    11 => "B" + hex,
                    12 => "C" + hex,
                    13 => "D" + hex,
                    14 => "E" + hex,
                    15 => "F" + hex,
                    _ => val + hex,
                };
                num /= 16;
            }
            Console.WriteLine($"Seu número em hexadecimal: {hex} \n");
            return hex;
        }

        public static int HexToDec(string hex)
        {
            if (Regex.IsMatch(hex.ToUpper(), @"[G-Z]") || hex == "")
            {
                Console.WriteLine("Sua entrada não é um número hexadecimal! \n");
                return 0;
            }
            int num = 0;
            int power = hex.Length - 1;
            hex = hex.ToUpper();
            for (int i = 0; i < hex.Length; i++)
            {
                char c = hex[i];
                num += c switch
                {
                    'A' => 10 * (int)Math.Pow(16, power),
                    'B' => 11 * (int)Math.Pow(16, power),
                    'C' => 12 * (int)Math.Pow(16, power),
                    'D' => 13 * (int)Math.Pow(16, power),
                    'E' => 14 * (int)Math.Pow(16, power),
                    'F' => 15 * (int)Math.Pow(16, power),
                    _ => int.Parse(c.ToString()) * (int)Math.Pow(16, power),
                };
                power--;
            }
            Console.WriteLine($"Seu número em decimal: {num}  \n");
            return num;
        }
    }
}
