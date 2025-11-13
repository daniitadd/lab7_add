using System;
using System.Windows.Forms;

namespace lab7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string newline = "\r\n";
        public static string planText = "";
        public static string resultText = "";
        public static int j = 1;

        // ======== Абстракція ========
        public abstract class Flower
        {
            private string name;
            private string color;
            private double height;

            // ======== Інкапсуляція ========
            public string Name
            {
                get { return name; }
                set { name = value.Length > 0 ? value : "Невідома квітка"; }
            }

            public string Color
            {
                get { return color; }
                set { color = value; }
            }

            public double Height
            {
                get { return height; }
                set { height = (value >= 0) ? value : 0; }
            }

            // Абстрактний метод (без реалізації)
            public abstract void Grow();

            // Віртуальний метод (може бути перевизначений)
            public virtual void Smell()
            {
                Form1.resultText += $"{Form1.j}. Квітка {Name} має приємний аромат{Form1.newline}";
                Form1.j++;
            }
        }

        // ======== Успадкування ========
        public class Rose : Flower
        {
            public bool HasThorns { get; set; }

            public override void Grow()
            {
                Form1.resultText += $"{Form1.j}. Роза {Name} розквітає повільно й елегантно{Form1.newline}";
                Form1.j++;
            }

            public override void Smell()
            {
                Form1.resultText += $"{Form1.j}. Роза {Name} пахне ніжно та яскраво{Form1.newline}";
                Form1.j++;
            }
        }

        public class Tulip : Flower
        {
            public string Shape { get; set; }

            public override void Grow()
            {
                Form1.resultText += $"{Form1.j}. Тюльпан {Name} тягнеться до сонця{Form1.newline}";
                Form1.j++;
            }
        }

        public class Chamomile : Flower
        {
            public int Petals { get; set; }

            public override void Grow()
            {
                Form1.resultText += $"{Form1.j}. Ромашка {Name} росте на полі серед трав{Form1.newline}";
                Form1.j++;
            }

            public override void Smell()
            {
                Form1.resultText += $"{Form1.j}. Ромашка {Name} має ніжний, спокійний аромат{Form1.newline}";
                Form1.j++;
            }
        }

        // ======== КНОПКА 1 =========
        private void button1_Click(object sender, EventArgs e)
        {
            planText = "ПЛАН ВИКЛИКІВ МЕТОДІВ" + newline;
            resultText = "РЕЗУЛЬТАТ ВИКОНАННЯ" + newline;
            j = 1;

            int step = 1;
            planText += $"{step++}. Створити об'єкти квітів: Роза, Тюльпан, Ромашка{newline}";
            planText += $"{step++}. Викликати метод Grow() для кожної квітки{newline}";
            planText += $"{step++}. Викликати метод Smell() для кожної квітки{newline}";
            planText += $"{step++}. Порівняти, як спрацьовує поліморфізм при викликах методів{newline}";

            // === Створення об'єктів ===
            Flower rose = new Rose() { Name = "Червона троянда", Color = "червона", Height = 0.5, HasThorns = true };
            Flower tulip = new Tulip() { Name = "Жовтий тюльпан", Color = "жовтий", Height = 0.4, Shape = "овальна" };
            Flower chamomile = new Chamomile() { Name = "Біла ромашка", Color = "біла", Height = 0.3, Petals = 16 };

            Flower[] flowers = { rose, tulip, chamomile };

            // === Поліморфізм у дії ===
            foreach (Flower f in flowers)
            {
                f.Grow();
            }

            foreach (Flower f in flowers)
            {
                f.Smell();
            }

            label1.Text = planText;
            label2.Text = resultText;
        }

        // ======== КНОПКА 2 =========
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
