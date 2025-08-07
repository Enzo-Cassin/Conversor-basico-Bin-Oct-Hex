using Conversor.Classes;

namespace Conversor;

public class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Menu();
            Console.WriteLine("Deseja realizar outra operação?\n 1 - Sim\n 2 - Não");
            string choice = Console.ReadLine();
            if (choice == "1") continue;
            break;
        }
    }

    public static void Menu()
    {
        Console.Clear();
        Console.WriteLine("Oque deseja fazer?\n1 - Transformar um decimal para binario/octal/hexadecimal\n2 - Transformar um binario/octal/hexadecimal para decimal");
        Console.Write("Digite o número da operação que deseja realizar: ");
        string option = Console.ReadLine();
        if (option == "1") MenuDecTo();
        else if (option == "2") MenuToDec();
        else Console.WriteLine("Não há essa opção!");
    }

    public static void MenuDecTo()
    {
        Console.WriteLine("Deseja traduzir seu número para:\n1 - Binário\n2 - Octal\n3 - Hexadecimal\n(Digite o número da sua escolha)");
        string c = Console.ReadLine();
        if (c != "1" && c != "2" && c != "3")
        {
            Console.WriteLine("Não há essa opção!");
            return;
        }
        Console.Write("Digite um número: ");
        string val = Console.ReadLine();
        switch (c)
        {
            case "1": ConversorBinario.DecToBin(val); break;
            case "2": ConversorOctal.DecToOct(val); break;
            case "3": ConversorHexaDecimal.DecToHex(val); break;
        }
    }

    public static void MenuToDec()
    {
        Console.WriteLine("Qual operação deseja realizar: \n1 - Binário para decimal\n2 - Octal para decimal\n3 - Hexadecimal para decimal\n(Digite o número da sua escolha)");
        string c = Console.ReadLine();
        if (c != "1" && c != "2" && c != "3")
        {
            Console.WriteLine("Não há essa opção!");
            return;
        }
        Console.Write("Digite um número: ");
        string val = Console.ReadLine();
        switch (c)
        {
            case "1": ConversorBinario.BinToDec(val); break;
            case "2": ConversorOctal.OctToDec(val); break;
            case "3": ConversorHexaDecimal.HexToDec(val); break;
        }
    }
}
