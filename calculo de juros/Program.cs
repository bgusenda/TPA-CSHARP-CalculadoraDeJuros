using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculo_de_juros
{
    class Program
    {
        static double i, t, J, M;
        static double C = 0.20;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("- O que deseja calcular? -\n[1] Calculo de Capital\n[2] Calculo dos Juros\n[3] Calculo da Taxa" +
                    "\n[4] Calculo do Tempo\n[5] Calculo do Mutante\n[0] Fechar");
                int esc = int.Parse(Console.ReadLine());
                Console.Clear();
                switch (esc) {
                    case 1:
                        capital();
                        break;
                    case 2:
                        juros();
                        break;
                    case 3:
                        taxa();
                        break;
                    case 4:
                        tempo();
                        break;
                    case 5:
                        Console.WriteLine("- O que você deseja fazer? -\n[1] Calcular o Motante com os valores anterioes\n[2] Calcular o montante com novos valores\n[0] Retornar");
                        esc = int.Parse(Console.ReadLine());
                        switch (esc)
                        {
                            case 1:
                                montanteAntigosValores();
                                break;
                            case 2:
                                montanteNovosValores();
                                break;
                            case 0:
                                break;
                        }
                        break;
                    case 0:
                        Environment.Exit(0);
                        break;
                }
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }

            // capital calculo: C = J / ( i * t )
            // taxa calculo: i = J / ( C * t )
            // tempo calculo: t = J / ( C * i )
            // montante calculo: M = C + J 
            // juros calculo: J = C * i * t

            // i = i / 100;

        }
        static void capital()
        {
            Console.Write("- Cálculo Capital -\n\nDigite o valor dos Juros: ");
            J = double.Parse(Console.ReadLine());
            Console.Write("Digite o valor da taxa: ");
            i = double.Parse(Console.ReadLine());
            i = i / 100;
            Console.Write("Digite o tempo: ");
            t = double.Parse(Console.ReadLine());
            C = J / (i * t);
            C = C / 100;
            Console.WriteLine($"\nA Capital é de: {C}");

        }
        static void juros()
        {
            Console.Write("- Cálculo Juros -\n\nDigite o valor da Capital: ");
            C = double.Parse(Console.ReadLine());
            Console.Write("Digite o valor da taxa: ");
            i = double.Parse(Console.ReadLine());
            i = i / 100;
            Console.Write("Digite o tempo: ");
            t = double.Parse(Console.ReadLine());
            J = C * i * t;
            Console.WriteLine($"\nOs juros é de: {J}");

        }
        static void taxa()
        {
            Console.Write("- Cálculo Taxa -\n\nDigite o valor da Capital: ");
            C = double.Parse(Console.ReadLine());
            Console.Write("Digite o valor dos Juros: ");
            J = double.Parse(Console.ReadLine());
            Console.Write("Digite o tempo: ");
            t = double.Parse(Console.ReadLine());
            i = J / (C * t);
            Console.WriteLine($"\nA taxa é de: {i}");
        }
        static void tempo()
        {
            Console.Write("- Cálculo Tempo -\n\nDigite o valor da Capital: ");
            C = double.Parse(Console.ReadLine());
            Console.Write("Digite o valor dos Juros: ");
            J = double.Parse(Console.ReadLine());
            Console.Write("Digite o valor da taxa: ");
            i = double.Parse(Console.ReadLine());
            t = J / (C * i);
            Console.WriteLine($"\nO tempo é de: {t}");
        }
        static void montanteAntigosValores()
        {
            Console.Write("- Cálculo Montante (antigo valores) -\n\n");
            M = C + J;
            Console.WriteLine($"\n{C} e {J} A Montante é de: {M}");
        }
        static void montanteNovosValores()
        {
            Console.Write("- Cálculo Montante (novos valores) -\n\nDigite o valor da Capital: ");
            C = double.Parse(Console.ReadLine());
            Console.Write("Digite o valor da taxa: ");
            i = double.Parse(Console.ReadLine());
            i = i / 100;
            Console.Write("Digite o tempo: ");
            t = double.Parse(Console.ReadLine());
            double iC = Math.Pow((1 + i), t);
            M = iC * C;
            Console.WriteLine($"\nA Montante é de: {M}");
        }
    }
}
