using System;

namespace CalculadoraDeIR
{
    class Program
    {
        static void Main(string[] args)
        {
            {
                bool executar = true;

                while (executar)
                {
                    Console.Clear();

                    Console.WriteLine("===== CALCULADORA DE IR 2026 =====");
                    Console.WriteLine("\n1 - Calculadora Mensal");
                    Console.WriteLine("2 - Calculadora Anual");
                    Console.WriteLine("0 - Sair");

                    Console.WriteLine("\nSimulação de IR pelo modelo simplificado.");

                    Console.WriteLine("\nEscolha uma opção:");

                    string opcao = Console.ReadLine() ?? "";

                    switch (opcao)
                    {
                        case "1":
                            CalculadoraMensal();
                            break;

                        case "2":
                            CalculadoraAnual();
                            break;

                        case "0":
                            executar = false;
                            break;

                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }

                    if (executar)
                    {
                        Console.WriteLine("\nPressione ENTER para voltar ao menu.");
                        Console.ReadLine();
                    }
                }
            }
        }

        static void CalculadoraMensal()
        {
            Console.WriteLine("Calculadora de IR!");
            Console.WriteLine("Informe o valor do seu salário mensal: ");
            decimal salarioBruto;
            decimal aliquota;
            decimal parcela;
            decimal reducao;
            decimal impostoFinal;

            if (!decimal.TryParse(Console.ReadLine(), out salarioBruto) || salarioBruto <= 0)
            {
                Console.WriteLine("Informe um salário válido!");
                return;
            }

            decimal baseDeCalculo = CalcularBase(salarioBruto);
            (aliquota, parcela) = IdentificarFaixa(baseDeCalculo);
            decimal impostoDevido = CalcularImposto(baseDeCalculo, aliquota, parcela);
            reducao = CalcularReducao(salarioBruto, impostoDevido);
            impostoFinal = impostoDevido - reducao;
            decimal aliquotaEfetiva = CalcularAliquotaEfetiva(impostoFinal, salarioBruto);

            Console.WriteLine("\n--- RESULTADO MENSAL ---");
            Console.WriteLine($"Salário bruto: {salarioBruto:C2}");
            Console.WriteLine($"Imposto de Renda: {impostoFinal:C2}");
            Console.WriteLine($"Salário após IR: {salarioBruto - impostoFinal:C2}");

            Console.WriteLine("\nDeseja visualizar o cálculo detalhado? (S/N)");

            string detalhes = Console.ReadLine() ?? "";

            if (detalhes.ToUpper() == "S")
            {
                Console.WriteLine("\n===== DEMONSTRATIVO COMPLETO =====");

                Console.WriteLine($"Base de cálculo: {baseDeCalculo:C2}");
                Console.WriteLine($"Alíquota: {aliquota:P2}");
                Console.WriteLine($"Parcela a deduzir: {parcela:C2}");
                Console.WriteLine($"Imposto devido antes da redução: {impostoDevido:C2}");
                Console.WriteLine($"Redução: {reducao:C2}");
                Console.WriteLine($"Alíquota efetiva: {aliquotaEfetiva:F2}%");
            }
        }

        static decimal CalcularBase(decimal salarioBruto)
        {
            return Math.Max(0, salarioBruto - 607.20m);
        }

        static decimal CalcularImposto(decimal baseDeCalculo, decimal aliquota, decimal parcela)
        {
            return Math.Max(0, (baseDeCalculo * aliquota) - parcela);
        }

        static decimal CalcularAliquotaEfetiva(decimal impostoFinal, decimal salarioBruto)
        {
            return impostoFinal / salarioBruto * 100;
        }

        static decimal CalcularReducao(decimal salarioBruto, decimal impostoDevido)
        {
            decimal reducao;

            if (salarioBruto <= 5000)
            {
                reducao = impostoDevido;
            }
            else if (salarioBruto <= 7350)
            {
                reducao = 978.62m - (0.133145m * salarioBruto);
            }
            else
            {
                reducao = 0;
            }

            reducao = Math.Max(0, reducao);
            reducao = Math.Min(impostoDevido, reducao);

            return reducao;
        }

        static (decimal, decimal) IdentificarFaixa(decimal baseDeCalculo)
        {
            if (baseDeCalculo <= 2428.80m)
                return (0m, 0m);

            else if (baseDeCalculo <= 2826.65m)
                return (0.075m, 182.16m);

            else if (baseDeCalculo <= 3751.05m)
                return (0.15m, 394.16m);

            else if (baseDeCalculo <= 4664.68m)
                return (0.225m, 675.49m);

            else
                return (0.275m, 908.73m);
        }

        static decimal CalcularBaseAnual(decimal rendaAnual)
        {
            decimal deducaoAnual = Math.Min(rendaAnual * 0.20m, 17640m);

            return Math.Max(0, rendaAnual - deducaoAnual);
        }

        static (decimal, decimal) IdentificarFaixaAnual(decimal baseAnual)
        {
            if (baseAnual <= 29145.60m)
                return (0m, 0m);

            else if (baseAnual <= 33919.80m)
                return (0.075m, 2185.92m);

            else if (baseAnual <= 45012.60m)
                return (0.15m, 4729.91m);

            else if (baseAnual <= 55976.16m)
                return (0.225m, 8105.85m);

            else
                return (0.275m, 10904.66m);
        }

        static decimal CalcularReducaoAnual(decimal rendaAnual, decimal impostoDevido)
        {
            decimal reducao;

            if (rendaAnual <= 60000m)
                reducao = 2694.15m;

            else if (rendaAnual <= 88200m)
                reducao = 8429.73m - (0.095575m * rendaAnual);

            else
                reducao = 0;

            reducao = Math.Max(0, reducao);
            reducao = Math.Min(impostoDevido, reducao);

            return reducao;
        }
        static void CalculadoraAnual()
        {
            Console.WriteLine("Calculadora de IR Anual - 2026");
            Console.WriteLine("Informe sua renda tributável anual:");

            if (!decimal.TryParse(Console.ReadLine(), out decimal rendaAnual) || rendaAnual <= 0)
            {
                Console.WriteLine("Informe uma renda válida!");
                return;
            }

            Console.WriteLine("Informe o total de IR retido durante o ano:");

            if (!decimal.TryParse(Console.ReadLine(), out decimal impostoRetido) || impostoRetido < 0)
            {
                Console.WriteLine("Informe um valor válido!");
                return;
            }

            decimal baseAnual = CalcularBaseAnual(rendaAnual);

            (decimal aliquota, decimal parcela) = IdentificarFaixaAnual(baseAnual);

            decimal impostoDevido = CalcularImposto(baseAnual, aliquota, parcela);

            decimal reducao = CalcularReducaoAnual(rendaAnual, impostoDevido);

            decimal impostoFinal = impostoDevido - reducao;

            decimal aliquotaEfetiva = CalcularAliquotaEfetiva(impostoFinal, rendaAnual);

            decimal saldo = impostoRetido - impostoFinal;

            Console.WriteLine("\n--- RESULTADO ANUAL ---");
            Console.WriteLine($"Renda anual: {rendaAnual:C2}");
            Console.WriteLine($"Imposto de Renda: {impostoFinal:C2}");
            Console.WriteLine($"Imposto já pago: {impostoRetido:C2}");

            if (saldo > 0)
            {
                Console.WriteLine($"Restituição: {saldo:C2}");
            }
            else if (saldo < 0)
            {
                Console.WriteLine($"Imposto a pagar: {Math.Abs(saldo):C2}");
            }
            else
            {
                Console.WriteLine("Não há imposto a pagar ou restituir.");
            }

            Console.WriteLine("\nDeseja visualizar o cálculo detalhado? (S/N)");

            string detalhes = Console.ReadLine() ?? "";

            if (detalhes.ToUpper() == "S")
            {
                Console.WriteLine("\n===== DEMONSTRATIVO COMPLETO =====");
                Console.WriteLine($"Dedução anual: {rendaAnual - baseAnual:C2}");
                Console.WriteLine($"Base de cálculo: {baseAnual:C2}");
                Console.WriteLine($"Alíquota: {aliquota:P2}");
                Console.WriteLine($"Parcela a deduzir: {parcela:C2}");
                Console.WriteLine($"Imposto antes da redução: {impostoDevido:C2}");
                Console.WriteLine($"Redução: {reducao:C2}");
                Console.WriteLine($"Alíquota efetiva: {aliquotaEfetiva:F2}%");
            }
        }
    }
}