namespace AntsFlyweightApp.Flyweight
{
    public class AntColony
    {
        private List<Ant> ants = new List<Ant>();
        private AntFactory factory = new AntFactory();

        public void AddAnts(string typeName, int count, int width, int height, Random rnd)
        {
            AntType type = factory.GetAntType(typeName);
            for (int i = 0; i < count; i++)
            {
                float x = rnd.Next(20, Math.Max(21, width - 20));
                float y = rnd.Next(20, Math.Max(21, height - 20));
                float angle = rnd.Next(0, 360);
                ants.Add(new Ant(x, y, angle, type));
            }
        }

        public void Update(int width, int height, Random rnd)
        {
            foreach (Ant a in ants)
                a.Move(width, height, rnd);
        }

        public void Draw(Graphics g)
        {
            foreach (Ant a in ants)
                a.Draw(g);
        }

        public void Clear()
        {
            ants.Clear();
        }

        public int AntCount
        {
            get { return ants.Count; }
        }

        public int TypeCount
        {
            get { return factory.Count; }
        }
    }
}
