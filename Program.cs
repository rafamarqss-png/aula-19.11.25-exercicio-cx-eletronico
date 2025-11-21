namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o valor do Saque: ");
            var entrada = Console.ReadLine();
            var valor = Convert.ToInt32(entrada);

            var qtdNotas200 = valor / 200;
            valor = valor - (qtdNotas200 * 200);
            if (qtdNotas200 > 0)
                Console.WriteLine($"Entregando {qtdNotas200} de R$ 200,00 - Faltam {valor.ToString("C", )} reais do valor original do saque...");

            var qtdNotas100 = valor / 100;
            valor = valor - (qtdNotas100 * 100);
            if (qtdNotas100 > 0)
                Console.WriteLine($"Entregando {qtdNotas100} de R$ 100,00 - Faltam {valor.ToString("C", )} reais do valor original do saque...");

            var qtdNotas50 = valor / 50;
            valor = valor - (qtdNotas50 * 50);
            if (qtdNotas50 > 0)
                Console.WriteLine($"Entregando {qtdNotas50} de R$ 50,00 - Faltam {valor.ToString("C", )} reais do valor original do saque...");

            var qtdNotas20 = valor / 20;
            valor = valor - (qtdNotas20 * 20);
            if (qtdNotas20 > 0)
                Console.WriteLine($"Entregando {qtdNotas20} de R$ 20,00 - Faltam {valor.ToString("C", )} reais do valor original do saque...");

            var qtdNotas10 = valor / 10;
            valor = valor - (qtdNotas10 * 10);
            if (qtdNotas10 > 0)
                Console.WriteLine($"Entregando {qtdNotas10} de R$ 10,00 - Faltam {valor.ToString("C", )} reais do valor original do saque...");

            var qtdNotas5 = valor / 5;
            valor = valor - (qtdNotas5 * 5);
            if (qtdNotas5 > 0)
                Console.WriteLine($"Entregando {qtdNotas5} de R$ 5,00 - Faltam {valor.ToString("C", ptBR)} reais do valor original do saque...");

            var qtdNotas2 = valor / 2;
            valor = valor - (qtdNotas2 * 2);
            if (qtdNotas2 > 0)
                Console.WriteLine($"Entregando {qtdNotas2} de R$ 2,00 - Faltam {valor.ToString("C", )} reais do valor original do saque...");

            if (valor > 0)
                Console.WriteLine($"Entregando 1 de R$ 1,00");
        }
    }
}

