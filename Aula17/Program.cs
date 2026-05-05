namespace Aula17;

public class Program
{
    public static void Main()
    {
        string separator = "-----------------------------";
        //1. Declaração com inicialização de valores
        List<string> fruits = new List<string>()
        {
            "Manga",
            "Abacate",
            "Pera",
        };

        //2. Acessar os valores
        Console.WriteLine(fruits[2]);
        Console.WriteLine(separator);

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        //3. Adicionar elementos
        fruits.Add("Maçã");
        fruits.Add("Laranja");

        Console.WriteLine(separator);

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine(separator);

        //4. Remover elementos
        fruits.Remove("Manga");

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine(separator);

        //5. Contar elementos
        Console.WriteLine("Quantidade de Frutas: " + fruits.Count);

        Console.WriteLine(separator);

        //6. Modificar um elemento
        fruits[0] = "Cereja";

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine(separator);

        //7. Limpar a lista
        fruits.Clear();

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine(separator);

        //8. Declarar sem inicialização de valores
        List<int> numbers = new List<int>();

        numbers.Add(67);
        numbers.Add(34);
        numbers.Add(89);

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}