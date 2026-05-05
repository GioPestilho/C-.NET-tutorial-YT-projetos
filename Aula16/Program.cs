namespace Aula16;

public class Program
{
    public static void Main()
    {
        //1. Declaração de array inicializando com valores
        string[] fruits = {"Maçã", "Banana", "Cereja", "Manga", "Morango"};

        //2. Acessar elementos do array
        Console.WriteLine(fruits[0]);

        Console.WriteLine();

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine();

        //3. Contagem de índices
        Console.WriteLine("Quantidade de índices " + fruits.Length);

        Console.WriteLine();

        //4. Modificar um elemento do array
        Console.WriteLine("Fruta original do índice 1: " + fruits[1]);
        fruits[1] = "Laranja";
        Console.WriteLine("Nova fruta do índice 1: " + fruits[1]);

        Console.WriteLine();

        //5. Declaração de array sem inicializar com valores
        int[] numbers = new int[3];
        numbers[0] = 67;
        numbers[1] = 33;
        numbers[2] = 69;


        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

    }
}