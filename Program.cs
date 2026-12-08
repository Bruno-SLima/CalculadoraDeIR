using System;

namespace CalculadoraDeIR
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculadora de IR!");
            Console.WriteLine("Informe o valor do seu salário mensal: ");
            double salarioBruto = double.Parse(Console.ReadLine());
            double baseDeCalculo = salarioBruto - 607.20;
            double aliquota;
            double parcela;
            double reducao;

            if(baseDeCalculo <= 2428.80) {aliquota = 0; parcela = 0;}
            else if(baseDeCalculo >= 2428.81 && baseDeCalculo <= 2826.65) {aliquota = 0.075; parcela = 182.16;}
            else if(baseDeCalculo >= 2826.66 && baseDeCalculo <= 3751.05) {aliquota = 0.15; parcela = 394.16;}
            else if(baseDeCalculo >= 3751.06 && baseDeCalculo <= 4664.68) {aliquota = 0.225; parcela = 675.49;}
            else {aliquota = 0.275; parcela = 908.73;}

            double impostoDevido = (baseDeCalculo * aliquota) - parcela;

            if(salarioBruto <= 5000) {reducao = impostoDevido;}
            else if(salarioBruto >= 5000.01 && salarioBruto <= 7350) {reducao = 978.62 -(0.133145 * salarioBruto);}
            else {reducao = 0;}

            


            
            Console.WriteLine($"Imposto devido: {impostoDevido:C2}");
            Console.WriteLine(aliquota);
            Console.WriteLine(parcela);
        }
    }
}