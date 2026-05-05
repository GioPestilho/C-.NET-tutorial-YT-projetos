namespace Aula23;

public class Program
{
    public static void Main()
    {
        //1. Criar a instância do objeto
        var bankGoldBank = new Bank();
        bankGoldBank.Name = "Gold Bank";
        bankGoldBank.Id = 67676;

        //2. Métodos da instancia da classe bank
        bankGoldBank.RequestCard();
    }
}