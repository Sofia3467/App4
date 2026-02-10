using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // описываем переменные
            double x, y, b =0;
            
            // пытаем преобразовать строку из textBox1.Text в целое число
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1 == false) // если возникла ли ошибка преобразования
            {                  // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return; // заканчиваем работу метода
            }
            // пытаем преобразовать строку из textBox2.Text в целое число
            bool rez2 = double.TryParse(textBox2.Text, out y);
            if (rez2 == false) // если возникла ли ошибка преобразования
            {                  // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
                return; // заканчиваем работу метода
            }
            string ss = listBox1.SelectedItem.ToString();
            switch (ss)
            {
                case "+":
                    b=x+y;
                    break;
                case "-":
                    b = x - y;
                    break;
                case "*":
                    b = x * y;
                    break;
                case "/":
                    b = x / y;
                    break;

            }
            string cStr = b.ToString();
            textBox3.Text = cStr;
        

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
