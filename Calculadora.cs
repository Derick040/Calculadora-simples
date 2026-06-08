using System;
class Calculator
{
    static void Main()
    {
        // Variáveis para acesso de dados
        string? readResult;
        string menuSelection = "";
        double num1;
        double num2;

        // flag
        bool exitProgram = false;

        do
        {
            // display menu
            Console.Clear();
            Console.WriteLine("   === CALCULADORA ===");
            Console.WriteLine("1. Operação de adição");
            Console.WriteLine("2. Operação de subtração");
            Console.WriteLine("3. Operação de multiplicação");
            Console.WriteLine("4. Operação de divisão");
            Console.WriteLine("5. Sair");

            readResult = Console.ReadLine();
            if (readResult != null)
            {
                menuSelection = readResult.ToLower();
            }

            switch (menuSelection)
            {
                case "1":
                    // Sum menu
                    Console.Clear();
                    Console.Write("Digite o Primeiro número: ");
                    readResult = Console.ReadLine();

                    if (double.TryParse(readResult, out  num1))
                    {
                        Console.Write("Digite o segundo número: ");
                        readResult = Console.ReadLine();

                        if (double.TryParse(readResult, out num2))
                        {
                            double result = num1 + num2; // Fórmula
                            Console.WriteLine(result);
                            Console.WriteLine();

                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                        else {
                            Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                        Console.WriteLine("Pressione a tecla 'Enter' para sair");
                        Console.ReadLine();
                    }
                    break;

                case "2":
                    // Subtraction menu
                    Console.Clear();
                    Console.Write("Digite o primeiro número: ");
                    readResult = Console.ReadLine();

                    if (double.TryParse(readResult, out num1))
                    {
                        Console.Write("Digite o segundo número: ");
                        readResult = Console.ReadLine();

                        if (double.TryParse(readResult, out num2))
                        {
                            double result = num1 - num2; // Fórmula
                            Console.WriteLine(result);
                            Console.WriteLine();

                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                        else {
                            Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                        Console.WriteLine("Pressione a tecla 'Enter' para sair");
                        Console.ReadLine();
                    }
                    break;

                case "3":
                    // Multiplication menu
                    Console.Clear();
                    Console.Write("Digite o primeiro número: ");
                    readResult = Console.ReadLine();

                    if (double.TryParse(readResult, out num1))
                    {
                        Console.Write("Digite o segundo número: ");
                        readResult = Console.ReadLine();

                        if (double.TryParse(readResult, out num2))
                        {
                            double result = num1 * num2; // Fórmula
                            Console.WriteLine(result);
                            Console.WriteLine();

                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                        else {
                            Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                        Console.WriteLine("Pressione a tecla 'Enter' para sair");
                        Console.ReadLine();
                    }
                    break;

                case "4":
                    // Division menu
                    Console.Clear();
                    Console.Write("Digite o primeiro número: ");
                    readResult = Console.ReadLine();

                    if (double.TryParse(readResult, out num1))
                    {
                        Console.Write("Digite o segundo número: ");
                        readResult = Console.ReadLine();

                        if (double.TryParse(readResult, out num2))
                        {
                            double result = num1 / num2; // Fórmula
                            Console.WriteLine(result);
                            Console.WriteLine();

                            Console.WriteLine("Pressione a tecla 'Enter' para sair.");
                            Console.ReadLine();
                        }
                        else {
                            Console.WriteLine($@"""{readResult}"" não é um caractere válido");
                            Console.WriteLine("Pressione a tecla 'Enter' para sair");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                    Console.WriteLine($@"""{readResult}"" não é um caractere numérico");
                    Console.WriteLine("Pressione a tecla 'Enter' para sair");
                    Console.ReadLine();
                    }
                    break;

                case "5":
                    exitProgram = true;
                    break;
            }
        } while (exitProgram == false);
    }
}