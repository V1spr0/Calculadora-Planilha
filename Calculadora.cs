using System;

public class Calculadora
{
    public double num1 { get; set; }
    public double num2 { get; set; }
    public double resultado { get; set; }

    public double soma()
    {
        return num1 + num2;
    }

    public double multiplicar()
    {
        resultado = num1 * num2;
        return resultado;
    }

    public double divisao()
    {
        return num1 / num2;
    }

    public double subtraçao()
    {
        return num1 - num2;
    }

    public double raizquadrada()
    {
        return Math.Sqrt(num1);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.Clear();
        Calculadora conta1 = new Calculadora();

        // Loop da calculadora
        bool loop = true;

        while (loop == true)
        {
            // Menu inicial onde o usuário escolhe a operação que deseja fazer
            Console.Clear();
            Console.WriteLine("Digite o número da operação que deseja fazer");
            Console.WriteLine("\n(1) soma \n(2) subtração \n(3) divisão \n(4) multiplicação \n(5) raiz quadrada");

            int resposta = int.Parse(Console.ReadLine());

            // Respostas
            switch (resposta)
            {
                case 1:
                    // Soma de dois números
                    Console.WriteLine("\nDigite dois números");
                    conta1.num1 = double.Parse(Console.ReadLine());
                    conta1.num2 = double.Parse(Console.ReadLine());
                    double resultadoSOM = conta1.soma();
                    Console.WriteLine(resultadoSOM);
                    break;

                case 2:
                    // Subtração entre dois números
                    Console.WriteLine("\nDigite dois números");
                    conta1.num1 = double.Parse(Console.ReadLine());
                    conta1.num2 = double.Parse(Console.ReadLine());
                    double resultadoSUB = conta1.subtraçao();
                    Console.WriteLine(resultadoSUB);
                    break;

                case 3:
                    // Divisão entre dois números
                    Console.WriteLine("\nDigite dois números");
                    conta1.num1 = double.Parse(Console.ReadLine());
                    conta1.num2 = double.Parse(Console.ReadLine());
                    double resultadoD = conta1.divisao();
                    Console.WriteLine(resultadoD);
                    break;

                case 4:
                    // Multiplicação entre dois números
                    Console.WriteLine("\nDigite dois números");
                    conta1.num1 = double.Parse(Console.ReadLine());
                    conta1.num2 = double.Parse(Console.ReadLine());
                    double resultadoM = conta1.multiplicar();
                    Console.WriteLine(resultadoM);
                    break;

                case 5:
                    // Raiz quadrada de um número
                    Console.WriteLine("\nDigite um número");
                    conta1.num1 = double.Parse(Console.ReadLine());
                    double resultadoRQ = conta1.raizquadrada();
                    Console.WriteLine(resultadoRQ);
                    break;

                default:
                    Console.WriteLine("\nOpção inválida.");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
