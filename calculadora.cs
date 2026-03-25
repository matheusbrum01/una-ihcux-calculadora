Console.WriteLine("=== Calculadora Simples ===");

Console.Write("Digite o primeiro número: ");
double n1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Digite o segundo número: ");
double n2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Escolha a operação:");
Console.WriteLine("1 - Soma");
Console.WriteLine("2 - Subtração");
Console.WriteLine("3 - Multiplicação");
Console.WriteLine("4 - Divisão");

int op = Convert.ToInt32(Console.ReadLine());

double resultado = 0;

switch (op)
{
    case 1:
        resultado = n1 + n2;
        break;
    case 2:
        resultado = n1 - n2;
        break;
    case 3:
        resultado = n1 * n2;
        break;
    case 4:
        if (n2 != 0)
            resultado = n1 / n2;
        else
        {
            Console.WriteLine("Erro: divisão por zero!");
            return;
        }
        break;
    default:
        Console.WriteLine("Opção inválida!");
        return;
}

Console.WriteLine($"Resultado: {resultado}");
