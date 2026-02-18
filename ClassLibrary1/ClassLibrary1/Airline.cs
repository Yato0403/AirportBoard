namespace AirportBoard.Library
{
    // Представляет авиакомпанию. 
    // Отношение агрегации: рейс связан с авиакомпанией, но авиакомпания существует независимо.
    public class Airline
    {
        public string Name { get; set; }
        public string Code { get; set; }

        public Airline(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public override string ToString()
        {
            return $"{Name} ({Code})";
        }
    }
}
