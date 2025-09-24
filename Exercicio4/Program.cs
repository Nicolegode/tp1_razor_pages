namespace Exercicio4
{
    public class TemperatureSensor
    {
        public event Action<double>? TemperatureExceeded;
        
        public void LerTemperatura(double temperatura)
        {
            Console.WriteLine($"Temperatura: {temperatura}°C");
            
            if (temperatura > 100)
            {
                TemperatureExceeded?.Invoke(temperatura);
            }
        }
    }
    
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Bem-vindo ao sistema de monitoramento de temperatura.");
            
            TemperatureSensor sensor = new TemperatureSensor();
            sensor.TemperatureExceeded += (_) => 
                Console.WriteLine($"PERIGO: Temperatura elevada detectada, está acima do limite seguro!");
            
            while (true)
            { 
                Console.Write("Digite a temperatura atual: ");
                string input = Console.ReadLine() ?? "";
                
                if (input == "sair") break;
                
                if (double.TryParse(input, out double temp))
                {
                    sensor.LerTemperatura(temp);
                }
            }
        }
    }
}