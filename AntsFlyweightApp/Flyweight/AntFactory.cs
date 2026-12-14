namespace AntsFlyweightApp.Flyweight
{
    public class AntFactory
    {
        public static string[] Names = { "Чорна мураха", "Руда мураха", "Мураха-солдат", "Крилата мураха" };

        private Dictionary<string, AntType> types = new Dictionary<string, AntType>();

        public AntType GetAntType(string name)
        {
            if (types.ContainsKey(name))
                return types[name];

            AntType type;
            if (name == "Чорна мураха")
                type = new AntType(name, Color.Black, 6, 2.5f, false);
            else if (name == "Руда мураха")
                type = new AntType(name, Color.FromArgb(180, 70, 20), 7, 2.0f, false);
            else if (name == "Мураха-солдат")
                type = new AntType(name, Color.FromArgb(110, 20, 20), 10, 1.2f, false);
            else
                type = new AntType(name, Color.FromArgb(60, 40, 30), 8, 3.0f, true);

            types.Add(name, type);
            return type;
        }

        public int Count
        {
            get { return types.Count; }
        }
    }
}
