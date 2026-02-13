using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr12_4_Neuimina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Car[] cars = new Car[10];
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < cars.Length; i++)
            {
                cars[i] = new Car();
                cars[i].nomer = i + 1;
            }
            UpdateGrid();
        }
        private void UpdateGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = cars;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int index = dataGridView1.CurrentRow.Index;
            if (double.TryParse(textBox1.Text, out double litri))
            {
                double neVlezlo = cars[index].Zapravka(litri);
                MessageBox.Show(neVlezlo == 0 ? "Все поместилось" : "Не поместилось" + neVlezlo);
                UpdateGrid();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int index = dataGridView1.CurrentRow.Index;
            if (double.TryParse(textBox2.Text, out double km))
            {
                string result = cars[index].Ehat(km);
                MessageBox.Show(result);
                UpdateGrid();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int index = dataGridView1.CurrentRow.Index;
            MessageBox.Show(cars[index].NadoZapravka() ? "Нужно заправиться" : "Бензина достаточно");
        }
    }
}
