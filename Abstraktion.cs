namespace OOPprinciples;

    //Abstaktion är en process där vi döljer komplexiteten i ett system genom att endast exponera de nödvändiga delarna.
    internal abstract class Betalningsmetod
{
    public abstract void Betala(decimal belopp);
}
internal class Kreditkort : Betalningsmetod
{
    public override void Betala(decimal belopp)
    {
        Console.WriteLine($"Betalar {belopp} med kreditkort.");
    }

}
