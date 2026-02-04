using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double input;
            if (!double.TryParse(textBox1.Text, out input))
            {
                MessageBox.Show("Введите число!");
                return;
            }

            string fromUnit = comboBox1.Text.Trim(); // берем текст, а не SelectedItem
            string toUnit = comboBox2.Text.Trim();

            // Проверяем, что единицы известны
            string[] validUnits = { "Цельсий", "Фаренгейт", "Кельвин" };
            if (Array.IndexOf(validUnits, fromUnit) == -1 || Array.IndexOf(validUnits, toUnit) == -1)
            {
                MessageBox.Show("Введите правильные единицы: Цельсий, Фаренгейт или Кельвин");
                return;
            }

            double result = ConvertTemperature(input, fromUnit, toUnit);
            label1.Text = result.ToString("F2");
        }
        private double ConvertTemperature(double value, string from, string to)
        {
            double tempInCelsius = value;

            // Переводим всё сначала в Цельсий
            switch (from)
            {
                case "Цельсий": tempInCelsius = value; break;
                case "Фаренгейт": tempInCelsius = (value - 32) * 5 / 9; break;
                case "Кельвин": tempInCelsius = value - 273.15; break;
            }

            // Переводим из Цельсия в нужную единицу
            switch (to)
            {
                case "Цельсий": return tempInCelsius;
                case "Фаренгейт": return tempInCelsius * 9 / 5 + 32;
                case "Кельвин": return tempInCelsius + 273.15;
                default: return tempInCelsius;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
    }
}
