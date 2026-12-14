using System.Drawing.Drawing2D;
using AntsFlyweightApp.Flyweight;

namespace AntsFlyweightApp
{
    public class DrawPanel : Panel
    {
        public DrawPanel()
        {
            DoubleBuffered = true;
        }
    }

    public class MainForm : Form
    {
        DrawPanel field = new DrawPanel();
        ComboBox cbType = new ComboBox();
        NumericUpDown numCount = new NumericUpDown();
        Button btnAdd = new Button();
        Button btnPause = new Button();
        Button btnClear = new Button();
        Label lblStats = new Label();
        ListBox lbLog = new ListBox();
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        AntColony colony = new AntColony();
        Random rnd = new Random();

        public MainForm()
        {
            Text = "Імітація руху мурашок (Легковаговик)";
            ClientSize = new Size(1100, 640);
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;

            field.SetBounds(10, 10, 790, 620);
            field.BackColor = Color.FromArgb(236, 222, 186);
            field.BorderStyle = BorderStyle.FixedSingle;
            field.Paint += Field_Paint;

            AddLabel("Вид мурашок:", 815, 15);
            cbType.SetBounds(815, 40, 270, 28);
            cbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbType.Items.AddRange(AntFactory.Names);
            cbType.SelectedIndex = 0;

            AddLabel("Кількість:", 815, 80);
            numCount.SetBounds(915, 78, 170, 28);
            numCount.Minimum = 1;
            numCount.Maximum = 500;
            numCount.Value = 20;

            btnAdd.SetBounds(815, 120, 270, 36);
            btnAdd.Text = "Додати мурашок";
            btnAdd.Click += BtnAdd_Click;

            btnPause.SetBounds(815, 162, 130, 36);
            btnPause.Text = "Пауза";
            btnPause.Click += BtnPause_Click;

            btnClear.SetBounds(955, 162, 130, 36);
            btnClear.Text = "Очистити";
            btnClear.Click += BtnClear_Click;

            lblStats.SetBounds(815, 212, 270, 70);
            lblStats.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            AddLabel("Робота фабрики легковаговиків:", 815, 290);
            lbLog.SetBounds(815, 315, 270, 200);

            Label info = new Label();
            info.SetBounds(815, 525, 270, 105);
            info.Text = "Кожна мураха зберігає тільки свої x, y і напрям. " +
                        "Колір, розмір, швидкість і пензлі для малювання - " +
                        "спільні в одному об'єкті AntType на кожен вид.";
            info.ForeColor = Color.DimGray;

            Controls.AddRange(new Control[] { field, cbType, numCount, btnAdd, btnPause, btnClear, lblStats, lbLog, info });

            timer.Interval = 30;
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateStats();
        }

        void AddLabel(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            Controls.Add(l);
        }

        void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = cbType.Text;
            int before = colony.TypeCount;

            colony.AddAnts(name, (int)numCount.Value, field.ClientSize.Width, field.ClientSize.Height, rnd);

            if (colony.TypeCount > before)
                lbLog.Items.Add("Створено новий AntType: " + name);
            else
                lbLog.Items.Add("Взято готовий AntType: " + name);
            lbLog.Items.Add("   + " + numCount.Value + " мурашок");
            lbLog.TopIndex = lbLog.Items.Count - 1;

            UpdateStats();
        }

        void BtnPause_Click(object sender, EventArgs e)
        {
            timer.Enabled = !timer.Enabled;
            btnPause.Text = timer.Enabled ? "Пауза" : "Старт";
        }

        void BtnClear_Click(object sender, EventArgs e)
        {
            colony.Clear();
            lbLog.Items.Add("Поле очищено (види AntType лишились у фабриці)");
            UpdateStats();
            field.Invalidate();
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            colony.Update(field.ClientSize.Width, field.ClientSize.Height, rnd);
            field.Invalidate();
        }

        void Field_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            colony.Draw(e.Graphics);
        }

        void UpdateStats()
        {
            lblStats.Text = "Мурашок на полі: " + colony.AntCount + Environment.NewLine +
                            "Об'єктів AntType: " + colony.TypeCount;
        }
    }
}
