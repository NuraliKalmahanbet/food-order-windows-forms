using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp48
{
    public partial class Form2 : Form
    {
        int countShawarma1, countShawarma2, countShawarma3;
        int costShawarma1, costShawarma2, costShawarma3;

        public Form2()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string space = new string(' ', 45);
            groupBox2.Text = "Ваш чек";

            label2.Text = "Магазин 'shawarma'\n\n";
            label2.Text = label2.Text + "Продажа" + new string(' ', 10) + DateTime.Now + "\n";
            if (countShawarma1 != 0)
                label2.Text = label2.Text + "Mexico\n" + space +
                    "1000 * " + countShawarma1 + " = " + costShawarma1 + "\n";
            if (countShawarma2 != 0)
                label2.Text = label2.Text + "Chicken\n" + space +
                    "900 * " + countShawarma2 + " = " + costShawarma2 + "\n";
            if (countShawarma3 != 0)
                label2.Text = label2.Text + "Cheese\n" + space +
                    "800 * " + countShawarma3 + " = " + costShawarma3 + "\n";
            label2.Text = label2.Text + "Итого" + new string(' ', 20) + (costShawarma1 + costShawarma2 + costShawarma3) + "\n";
            label2.Text = label2.Text + "В т.ч. НДС 12%" + new string(' ', 10) + ((costShawarma1 + costShawarma2 + costShawarma3) * 0.12);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            countShawarma1 = Convert.ToInt32(numericUpDown1.Value);
            countShawarma2 = Convert.ToInt32(numericUpDown2.Value);
            countShawarma3 = Convert.ToInt32(numericUpDown3.Value);

            costShawarma1 = countShawarma1 * 1000;
            costShawarma2 = countShawarma2 * 900;
            costShawarma3 = countShawarma3 * 800;

            label2.Text = "Товар Цена    Кол-во    Стоимость\n";
            if (countShawarma1 != 0)
                label2.Text = label2.Text + "Mexico\n           1000 x " + countShawarma1 + "     " + costShawarma1 + "\n";
            if (countShawarma2 != 0)
                label2.Text = label2.Text + "Chicken\n          900 x " + countShawarma2 + "     " + costShawarma2 + "\n";
            if (countShawarma3 != 0)
                label2.Text = label2.Text + "Cheese\n          800 x " + countShawarma3 + "     " + costShawarma3 + "\n";

        }
    }
}
