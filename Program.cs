using System;

namespace CalculadoraDeIR
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculadora de IR!");
            Console.WriteLine("Informe o valor do seu salário mensal: ");
            decimal salarioBruto;
            decimal aliquota;
            decimal parcela;
            decimal reducao;
            decimal impostoFinal;

            if (!decimal.TryParse(Console.ReadLine(), out salarioBruto) || salarioBruto < 0)
            {
                Console.WriteLine("Informe um salário válido!");
                return;
            }

            decimal baseDeCalculo = salarioBruto - 607.20m;

            if(baseDeCalculo <= 2428.8m) {aliquota = 0; parcela = 0;}   
            else if(baseDeCalculo <= 2826.65m) {aliquota = 0.075m; parcela = 182.16m;}
            else if(baseDeCalculo <= 3751.05m) {aliquota = 0.15m; parcela = 394.16m;}
            else if(baseDeCalculo <= 4664.68m) {aliquota = 0.225m; parcela = 675.49m;}
            else {aliquota = 0.275m; parcela = 908.73m;}

            decimal impostoDevido = (baseDeCalculo * aliquota) - parcela;

            impostoDevido = Math.Max(0, impostoDevido);

            if(salarioBruto <= 5000) {reducao = impostoDevido;}
            else if(salarioBruto <= 7350) {reducao = 978.62m -(0.133145m * salarioBruto);}
            else {reducao = 0;}

            reducao = Math.Max(0,reducao);
            reducao = Math.Min(impostoDevido,reducao);

            impostoFinal = impostoDevido - reducao;

            Console.WriteLine($"Imposto devido: {impostoDevido:C2}");
            Console.WriteLine(aliquota);
            Console.WriteLine(parcela);
            Console.WriteLine(impostoFinal);
        }
    }
}