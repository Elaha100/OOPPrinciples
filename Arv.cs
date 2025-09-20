using System.Security.Cryptography.X509Certificates;

namespace OOPprinciples
{
    // ARV = en klass kan ärva från en annan återanvända kod
    internal class Fordon
    {
        public string Märke { get; set; } = string.Empty;
        public Fordon(string märke) => Märke = märke;
        public virtual void Info()
        {
            Console.WriteLine($"Detta är ett fordon av märket {Märke}");
        }
    }
    internal class Bil : Fordon
    {
      public int Dörrar { get; set; }
        public Bil(string märke, int dörrar) : base(märke)=> Dörrar = dörrar;
        public object Public { get; } =new object();
        public override void Info()
        {
            Console.WriteLine($"Detta är en bil av märket {Märke} med {Dörrar} dörrar.");
        }
    }

    }
    
