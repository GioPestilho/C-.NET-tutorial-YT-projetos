namespace Aula24;

public class Program
{
    public static void Main()
    {
        //1. Criar instancia da classe Person
        var person1 = new Person();
        person1.Name = "Maria";

        //2. Métodos
        Console.WriteLine("Digite uma idade: ");
        int age = Convert.ToInt32(Console.ReadLine());

        //3. Chamar o método IfLegalPerson e guardar o resultado
        var result = person1.IfLegalPersonRefactorName(age, person1.Name);
        Console.WriteLine(result);
    }
}