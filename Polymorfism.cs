// Polymorfism = samma metod kan ha olika beteende i olika klasser
namespace OOPprinciples
{
    internal class Figur
    {
        public virtual void Rita()
        {
            Console.WriteLine("Ritar en figur.");
        }
    }

    internal class Cirkel : Figur
    {
        public override void Rita()
        {
            Console.WriteLine("Ritar en cirkel.");
        }
    }

    internal class Fyrkant : Figur
    {
        public override void Rita()
        {
            Console.WriteLine("Ritar en fyrkant.");
        }
    }
}
