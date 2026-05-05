namespace Aula07;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("========Operadores de Atribuição=========");

        //Inicializar variável

        int x = 10;
        Console.WriteLine("\nValor inicial de x: " + x);

        //Operador de atribuição simples (=)

        x = 35;

        Console.WriteLine("\nAtribuição simples(=)");
        Console.WriteLine("Valor de x: " + x);

        //Operadores de atribuição compostos

        x++; // Incremento

        Console.WriteLine("\nAtribuição composta, incremento (++)");
        Console.WriteLine("Novo valor de x: " + x);

        x+=4; // Incremento

        Console.WriteLine("\nAtribuição composta, incremento (+=)");
        Console.WriteLine("Novo valor de x: " + x);

        x-=10; // Decremento

        Console.WriteLine("\nAtribuição composta, decremento (-=)");
        Console.WriteLine("Novo valor de x: " + x);

        x*=2; // Multiplicação

        Console.WriteLine("\nAtribuição composta, multiplicação (*=)");
        Console.WriteLine("Novo valor de x: " + x);

        x/=10; // Divisão

        Console.WriteLine("\nAtribuição composta, multiplicação (/=)");
        Console.WriteLine("Novo valor de x: " + x);
    }
}