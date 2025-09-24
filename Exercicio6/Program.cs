namespace Exercicio6
{
    public class Logger
    {
        public void LogToConsole(string mensagem)
        {
            Console.WriteLine($"Console: {mensagem}");
        }
        
        public void LogToFile(string mensagem)
        {
            Console.WriteLine($"Arquivo: Gravado com sucesso - {mensagem}");
        }
        
        public void LogToDatabase(string mensagem)
        {
            Console.WriteLine($"Banco de dados: Registro inserido - {mensagem}");
        }
    }
    
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Gerenciador de Logs");
            Console.WriteLine("Salvando automaticamente em todos os destinos\n");
            
            Logger logger = new Logger();
            
            Action<string> multicastLogger = logger.LogToConsole;
            multicastLogger += logger.LogToFile;
            multicastLogger += logger.LogToDatabase;
            
            while (true)
            {
                Console.Write("Mensagem para log: ");
                string input = Console.ReadLine() ?? "";
                
                if (input.ToLower() == "sair")
                {
                    Console.WriteLine("Logs finalizados.");
                    break; 
                }
                
                if (!string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine();
                    multicastLogger(input);
                    Console.WriteLine("Log registrado em todos os sistemas\n");
                }
                else
                {
                    Console.WriteLine("Digite uma mensagem válida.");
                }
            }
        }
    }
}