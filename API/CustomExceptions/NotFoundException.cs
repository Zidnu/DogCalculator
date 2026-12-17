namespace API.CustomExceptions
{
    // Heitetään kun haettua resurssia ei löydy
    // esim. koira, käyttäjä, treeni
    public class NotFoundException : Exception
    {
        public NotFoundException() { }
        public NotFoundException(string message) : base(message) { }
    }
}