namespace AntsFlyweightApp.Flyweight
{
    public class AntType
    {
        public string name;
        public Color color;
        public float size;
        public float speed;
        public bool hasWings;

        private SolidBrush bodyBrush;
        private Pen legPen;
        private SolidBrush wingBrush;

        public AntType(string name, Color color, float size, float speed, bool hasWings)
        {
            this.name = name;
            this.color = color;
            this.size = size;
            this.speed = speed;
            this.hasWings = hasWings;

            bodyBrush = new SolidBrush(color);
            legPen = new Pen(color, 1.2f);
            wingBrush = new SolidBrush(Color.FromArgb(110, 200, 220, 255));
        }

        public void Draw(Graphics g, float x, float y, float angle)
        {
            var state = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(angle);

            float s = size;

            for (int i = -1; i <= 1; i++)
            {
                float lx = i * s * 0.35f;
                g.DrawLine(legPen, lx, 0, lx - s * 0.25f, -s * 0.9f);
                g.DrawLine(legPen, lx, 0, lx - s * 0.25f, s * 0.9f);
            }

            g.DrawLine(legPen, s * 0.9f, -s * 0.1f, s * 1.4f, -s * 0.5f);
            g.DrawLine(legPen, s * 0.9f, s * 0.1f, s * 1.4f, s * 0.5f);

            if (hasWings)
            {
                g.FillEllipse(wingBrush, -s * 0.9f, -s * 1.1f, s * 1.1f, s * 0.8f);
                g.FillEllipse(wingBrush, -s * 0.9f, s * 0.3f, s * 1.1f, s * 0.8f);
            }

            g.FillEllipse(bodyBrush, -s * 1.4f, -s * 0.45f, s * 0.9f, s * 0.9f);
            g.FillEllipse(bodyBrush, -s * 0.5f, -s * 0.28f, s * 0.8f, s * 0.56f);
            g.FillEllipse(bodyBrush, s * 0.3f, -s * 0.32f, s * 0.65f, s * 0.64f);

            g.Restore(state);
        }
    }
}
