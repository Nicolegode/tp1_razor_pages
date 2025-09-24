
namespace StringDelegatesDemo
{
    class Program
    {
        public delegate string StringTransform(string input);
        
        public static Func<string, string, string> ConcatenarNomes = (nome, sobrenome) => 
        {
            string resultado = $"{nome} {sobrenome}";
            Console.WriteLine($"🔗 Concatenação: '{nome}' + '{sobrenome}' = '{resultado}'");
            return resultado;
        };
        
        public static string ConverterParaMaiusculas(string input)
        {
            string resultado = input.ToUpper();
            Console.WriteLine($"🔤 Maiúsculas: '{input}' → '{resultado}'");
            return resultado;
        }
        
        public static string RemoverEspacos(string input)
        {
            string resultado = input.Replace(" ", "");
            Console.WriteLine($"✂️  Remover espaços: '{input}' → '{resultado}'");
            return resultado;
        }
        
        public static string AdicionarPrefixo(string input)
        {
            string resultado = $"Sr(a). {input}";
            Console.WriteLine($"👤 Adicionar prefixo: '{input}' → '{resultado}'");
            return resultado;
        }
        
        public static string AdicionarSufixo(string input)
        {
            string resultado = $"{input} - Usuário";
            Console.WriteLine($"🏷️  Adicionar sufixo: '{input}' → '{resultado}'");
            return resultado;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("📝 DEMONSTRAÇÃO DE DELEGATES ENCADEADOS");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();
            Console.WriteLine("🎯 PARTE 1: Concatenação com Func<string, string, string>");
            Console.WriteLine("-".PadRight(50, '-'));
            
            string nome = "Nicole";
            string sobrenome = "Gode";
            
            string nomeCompleto = ConcatenarNomes(nome, sobrenome);
            Console.WriteLine($"✅ Resultado final: '{nomeCompleto}'");
            Console.WriteLine();
            Console.WriteLine("🎯 PARTE 2: Delegates Encadeados (Multicast)");
            Console.WriteLine("-".PadRight(50, '-'));
            
            StringTransform transformacoes = ConverterParaMaiusculas;
            transformacoes += RemoverEspacos;
            
            Console.WriteLine("🔗 Delegates encadeados:");
            Console.WriteLine("   1. ConverterParaMaiusculas");
            Console.WriteLine("   2. RemoverEspacos");
            Console.WriteLine();
            
            string textoOriginal = "Nicole Gode";
            Console.WriteLine($"📝 Texto original: '{textoOriginal}'");
            Console.WriteLine();
            
            string resultado = transformacoes(textoOriginal);
            Console.WriteLine($"⚠️  ATENÇÃO: Apenas o último retorno é preservado!");
            Console.WriteLine($"✅ Resultado final: '{resultado}'");
            Console.WriteLine();
            
            Console.WriteLine("🎯 PARTE 3: Pipeline Manual (Forma Correta)");
            Console.WriteLine("-".PadRight(50, '-'));
            
            string entrada = ConcatenarNomes("Ana", "Silva");
            string passo1 = ConverterParaMaiusculas(entrada);
            string passo2 = RemoverEspacos(passo1);
            string passo3 = AdicionarPrefixo(passo2);
            string resultadoFinal = AdicionarSufixo(passo3);
            
            Console.WriteLine($"✅ Pipeline completo: '{resultadoFinal}'");
            Console.WriteLine();
            
            Console.WriteLine("🎯 PARTE 4: Pipeline com Método Auxiliar");
            Console.WriteLine("-".PadRight(50, '-'));
            
            string resultadoPipeline = ExecutarPipeline("Carlos", "Santos");
            Console.WriteLine($"✅ Resultado do pipeline: '{resultadoPipeline}'");
            Console.WriteLine();
            
            Console.WriteLine("🎯 PARTE 5: Análise do Comportamento");
            Console.WriteLine("-".PadRight(50, '-'));
            
            AnalisarComportamento();
            
            Console.WriteLine();
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("✅ DEMONSTRAÇÃO CONCLUÍDA");
            Console.WriteLine("=".PadRight(60, '='));
            
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
        
        public static string ExecutarPipeline(string nome, string sobrenome)
        {
            Console.WriteLine("🔄 Executando pipeline de transformações:");
            
            // Passo a passo do pipeline
            string resultado = ConcatenarNomes(nome, sobrenome);
            resultado = ConverterParaMaiusculas(resultado);
            resultado = RemoverEspacos(resultado);
            resultado = AdicionarPrefixo(resultado);
            resultado = AdicionarSufixo(resultado);
            
            return resultado;
        }
        
        public static void AnalisarComportamento()
        {
            Console.WriteLine("📊 ANÁLISE DO COMPORTAMENTO:");
            Console.WriteLine();
            
            StringTransform pipeline = null;
            
            pipeline += ConverterParaMaiusculas;
            pipeline += RemoverEspacos;
            pipeline += AdicionarPrefixo;
            
            Console.WriteLine("🔗 Delegate multicast com 3 métodos:");
            Console.WriteLine("   1. ConverterParaMaiusculas");
            Console.WriteLine("   2. RemoverEspacos");
            Console.WriteLine("   3. AdicionarPrefixo");
            Console.WriteLine();
            
            string teste = "João Silva";
            Console.WriteLine($"📝 Entrada: '{teste}'");
            Console.WriteLine();
            
            string resultadoMulticast = pipeline(teste);
            
            Console.WriteLine();
            Console.WriteLine("📋 CONCLUSÕES:");
            Console.WriteLine("   ❌ Delegates multicast executam TODOS os métodos");
            Console.WriteLine("   ❌ Mas retornam APENAS o último resultado");
            Console.WriteLine("   ❌ Os resultados intermediários são PERDIDOS");
            Console.WriteLine("   ✅ Para pipelines, use chamadas sequenciais");
            Console.WriteLine($"   ✅ Resultado multicast: '{resultadoMulticast}'");
        }
    }
}