namespace Exercicio5
{
    public class DownloadManager
    {
        public event Action<string>? DownloadCompleted;
        
        public void IniciarDownload(string nomeArquivo)
        {
            Console.WriteLine($"Preparando download do arquivo '{nomeArquivo}'...");
            Console.WriteLine("Processando... aguarde um momento.");
            
            Thread.Sleep(3000);
            
            OnDownloadCompleted(nomeArquivo);
        }
        
        private void OnDownloadCompleted(string nomeArquivo)
        {
            DownloadCompleted?.Invoke(nomeArquivo);
        }
    }
    
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Bem-vindo ao gerenciador de downloads!");
            Console.WriteLine();
            
            DownloadManager downloadManager = new DownloadManager();
            downloadManager.DownloadCompleted += (arquivo) => 
                Console.WriteLine($"Pronto! O arquivo '{arquivo}' foi baixado com sucesso.\n");
            
            while (true)
            {
                Console.Write("Qual arquivo você gostaria de baixar? (ou digite 'sair'): ");
                string input = Console.ReadLine() ?? "";
                
                if (input.ToLower() == "sair") 
                {
                    Console.WriteLine("Até logo! Obrigado por usar nosso sistema.");
                    break;
                } 
                
                if (!string.IsNullOrWhiteSpace(input))
                {
                    downloadManager.IniciarDownload(input);
                }
                else
                {
                    Console.WriteLine("Ops! Você precisa informar o nome do arquivo.");
                }
            }
        }
    }
}