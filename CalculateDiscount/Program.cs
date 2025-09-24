

namespace CalculateDiscount
{
    public delegate decimal CalculateDiscount(decimal preco);
    
    class Program
    {
        static void Main() 
        {
            Console.WriteLine("Sistema de Descontos");
            Console.WriteLine();
            
            Console.Write(@"Digite o preço: R\$ ");
            
            if (decimal.TryParse(Console.ReadLine(), out decimal preco))
            {
                CalculateDiscount desconto = AplicarDesconto;
                decimal precoFinal = desconto(preco);
                
                Console.WriteLine();
                Console.WriteLine(@$"Preço original: R\$ {preco:F2}");
                Console.WriteLine(@$"Desconto (10%): R\$ {preco * 0.10m:F2}");
                Console.WriteLine(@$"Preço final: R\$ {precoFinal:F2}");
            }
            else
            {
                Console.WriteLine("Valor inválido! Digite apenas números.");
            }
            
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
        
        static decimal AplicarDesconto(decimal preco)
        {
            return preco - (preco * 0.10m);
        }
    }
}