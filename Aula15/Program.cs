namespace Aula15;

public class Program
{
    public static void Main()
    {
        //Coleções (listas)

        List<int> NumberList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        foreach (int number in NumberList)
        {
            Console.WriteLine("O dobro do número da lista é " + number*2);
        }
    }
}