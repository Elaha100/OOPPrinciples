namespace OOPprinciples
{
    // Inkapsling: privat fält + kontrollerad åtkomst via metoder
    internal class Användare
    {
        private string lösenord = string.Empty;

        public void SetLösenord(string nyttLösenord)
        {
            lösenord = nyttLösenord;
        }

        public bool KollaLösenord(string försök)
        {
            return försök == lösenord;
        }
    }
}