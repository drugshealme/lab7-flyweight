namespace AntsFlyweightApp.Flyweight
{
    public class Ant
    {
        public float x;
        public float y;
        public float angle;
        private AntType type;

        public Ant(float x, float y, float angle, AntType type)
        {
            this.x = x;
            this.y = y;
            this.angle = angle;
            this.type = type;
        }

        public void Move(int width, int height, Random rnd)
        {
            angle += (float)(rnd.NextDouble() - 0.5) * 40;

            double rad = angle * Math.PI / 180;
            x += (float)Math.Cos(rad) * type.speed;
            y += (float)Math.Sin(rad) * type.speed;

            if (x < 10 || x > width - 10)
            {
                angle = 180 - angle;
                x = Math.Clamp(x, 10, width - 10);
            }
            if (y < 10 || y > height - 10)
            {
                angle = -angle;
                y = Math.Clamp(y, 10, height - 10);
            }
        }

        public void Draw(Graphics g)
        {
            type.Draw(g, x, y, angle);
        }
    }
}
