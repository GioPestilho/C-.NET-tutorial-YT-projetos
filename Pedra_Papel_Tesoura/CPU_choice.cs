using jokenpo;

namespace Pedra_Papel_Tesoura
{
    internal class CPU_choice
    {
        Program program = new Program();
        public Program.Choice choice()
        {
            Random random = new Random();
            
            Program.Choice cpuChoice = (Program.Choice)random.Next(0, 3);
            return cpuChoice;
        }
    }
}

