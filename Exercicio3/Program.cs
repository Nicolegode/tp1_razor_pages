namespace Exercicio3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Cálculo de Área ===");
            
            Console.Write("Insira o valor da base do retângulo: ");
            double baseRet = double.Parse(Console.ReadLine() ?? "0");
            
            Console.Write("Insira o valor da altura do retângulo: ");
            double altura = double.Parse(Console.ReadLine() ?? "0");
             
            Func<double, double, double> calcularArea = (b, h) => b * h;
            
            double area = calcularArea(baseRet, altura);
            
            Console.WriteLine($"\nÁrea Total1: {area:F2} m²");
            Console.ReadKey();
        }
    }
}