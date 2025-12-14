using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp18

{
    public partial class Form1 : Form
    {
        List<Student> students = new List<Student>();

        public Form1()
        {
            InitializeComponent();

            textBox1.Text = "Іваненко";
            textBox2.Text = "2022";
            textBox3.Text = "90.5";

            LoadFromFile();
        }

        // ===== ДОДАТИ СТУДЕНТА =====
        private void button1_Click(object sender, EventArgs e)
        {
            Student s = new Student(
                textBox1.Text,
                int.Parse(textBox2.Text),
                double.Parse(textBox3.Text)
            );

            students.Add(s);
            dataGridView1.Rows.Add(s.Name, s.Year, s.Rating);
        }

        // ===== ЗАПИС У ФАЙЛ =====
        private void button2_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("student.txt", true, Encoding.Default))
            {
                sw.WriteLine($"{textBox1.Text} {textBox2.Text} {textBox3.Text}");
            }
        }

        // ===== СЕРЕДНІЙ РЕЙТИНГ =====
        private void button3_Click(object sender, EventArgs e)
        {
            double sum = 0;

            foreach (Student s in students)
                sum += s.Rating;

            if (students.Count > 0)
                textBox4.Text = (sum / students.Count).ToString("0.00");
        }

        // ===== ПРО АВТОРА =====
        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Студент: Дейко Владислав Вячеславович\n" +
                "Лабораторна робота №34–35",
                "Про автора",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ===== ЗАКРИТИ =====
        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ===== ЗАВАНТАЖЕННЯ З ФАЙЛУ =====
        void LoadFromFile()
        {
            if (!File.Exists("student.txt")) return;

            using (StreamReader sr = new StreamReader("student.txt", Encoding.Default))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] m = line.Split(' ');
                    Student s = new Student(m[0], int.Parse(m[1]), double.Parse(m[2]));
                    students.Add(s);
                    dataGridView1.Rows.Add(s.Name, s.Year, s.Rating);
                }
            }
        }
    }
}

