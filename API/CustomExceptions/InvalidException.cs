namespace API.CustomExceptions
{
    public class InvalidException : Exception
    {
        // Heitetään kun söte tai toiminto rikkoo liiketoiintasääntöjä
        // esim. virheellinen tila tai matka
        public InvalidException() { }
        public InvalidException(string message) : base(message) { }
    }
}