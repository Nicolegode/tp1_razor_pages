namespace Exercicio7
{
    public class Logger
    {
        public void LogToConsole(string mensagem)
        {
            Console.WriteLine($"→ Console: {mensagem}");
        }
        
        public void LogToFile(string mensagem)
        {
            Console.WriteLine($"→ Arquivo: {mensagem} [salvo]");
        }
        
        public void LogToDatabase(string mensagem)
        {
            Console.WriteLine($"→ Database: {mensagem} [inserido]");
        }
    }
    
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Sistema de Logs | Versão Robusta");
            Console.WriteLine("Gerencie seus destinos de log de forma segura\n");
            
            Logger logger = new Logger();
            Action<string>? multicastLogger = null;
            
            while (true)
            {
                Console.WriteLine("Comandos disponíveis:");
                Console.WriteLine("  [1] Console   [2] Arquivo   [3] Database");
                Console.WriteLine("  [4] Reset     [5] Log       [0] Exit");
                Console.Write("\n> ");
                
                string opcao = Console.ReadLine() ?? "";
                Console.WriteLine();
                
                switch (opcao)
                {
                    case "1":
                        multicastLogger += logger.LogToConsole;
                        Console.WriteLine("Console habilitado");
                        break;
                        
                    case "2":
                        multicastLogger += logger.LogToFile;
                        Console.WriteLine("Arquivo habilitado");
                        break;
                        
                    case "3":
                        multicastLogger += logger.LogToDatabase;
                        Console.WriteLine("Database habilitado");
                        break; 
                        
                    case "4":
                        multicastLogger = null;
                        Console.WriteLine("Configurações resetadas");
                        break;
                        
                    case "5":
                        Console.Write("Mensagem: ");
                        string mensagem = Console.ReadLine() ?? "";
                        
                        if (!string.IsNullOrWhiteSpace(mensagem))
                        {
                            Console.WriteLine("\nProcessando...");
                            multicastLogger?.Invoke(mensagem);
                            
                            if (multicastLogger == null)
                            {
                                Console.WriteLine("Nenhum destino configurado");
                            }
                            else
                            {
                                Console.WriteLine("Log processado");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Mensagem inválida");
                        }
                        break;
                        
                    case "0":
                        Console.WriteLine("Finalizando sistema...");
                        return;
                        
                    default:
                        Console.WriteLine("Comando não reconhecido");
                        break;
                }
                
                Console.WriteLine();
            }
        }
    }
}