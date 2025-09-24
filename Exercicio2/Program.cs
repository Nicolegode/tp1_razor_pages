
namespace Exercicio2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Sistema Multilíngue ===");
            Console.WriteLine("Escolha: 1-Português 2-English 3-Español");
            Console.Write("Opção: ");
            var opcao = Console.ReadLine()??"1";
            
            Console.Write("Nome: ");
            var nome = Console.ReadLine()??"Usuário";
            
            Action<string> mensagem = opcao switch 
            {
                "1" => (n) => Console.WriteLine($"Olá, {n}! Bem-vindo ao nosso sistema!"),
                "2" => (n) => Console.WriteLine($"Hello, {n}! Welcome to our system!"),
                "3" => (n) => Console.WriteLine($"¡Hola, {n}! ¡Bienvenido a nuestro sistema!"),
                _ => (n) => Console.WriteLine($"Olá, {n}! Bem-vindo! (padrão)")
            };
            
            Console.WriteLine(); 
            mensagem(nome);
            
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}