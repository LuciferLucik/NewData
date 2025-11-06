using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using WindowsFormsApp2.ModelEF;

namespace WindowsFormsApp2
{
    public partial class FormAdd : Form
    {
        public FormAdd()
        {
            InitializeComponent();
        }

        private string Pic_Name;
        private List<Table_Motorbike> vsMotorbike = FormShowMot.DB.Table_Motorbike.ToList();

        private void FormAdd_Load(object sender, EventArgs e)
        {
            List<string> dictBrand = new List<string>();
            foreach (Table_Motorbike TB in vsMotorbike)
                dictBrand.Add(TB.Brand);
            dictBrand = dictBrand.Distinct().ToList();
            comboBox1.DataSource = dictBrand;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboBox1.Text) || String.IsNullOrEmpty(modelTextBox.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }
            try
            {
                Convert.ToInt32(mileageTextBox.Text);
                Convert.ToInt32(horsepowerTextBox.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и Пробег могут быть только целочисленные данные");
                return;
            }
            try
            {
                Convert.ToSingle(priceTextBox.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена могут быть только числа с плавающей точкой");
                return;
            }

            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл!");
                return;
            }

            Table_Motorbike NMotorbike = new Table_Motorbike();
            NMotorbike.ID = FLplus1();
            NMotorbike.Brand = comboBox1.Text;
            NMotorbike.Model = modelTextBox.Text;
            NMotorbike.Price = Convert.ToSingle(priceTextBox.Text);
            NMotorbike.Horsepower = Convert.ToInt32(horsepowerTextBox.Text);
            NMotorbike.Mileage = Convert.ToInt32(mileageTextBox.Text);
            NMotorbike.Picture = $@"{FLplus1()}{Path.GetExtension(Pic_Name)}";
            File.Copy(Pic_Name, $@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}");

            try
            {
                FormShowMot.DB.Table_Motorbike.Add(NMotorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            MessageBox.Show("Данные успешно добавлены!");
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp;*.jpg;*.png";
            DialogResult result = ofd.ShowDialog();
            if (DialogResult.OK == result)
            {
                Pic_Name = ofd.FileName;
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private int FLplus1()
        {
            int max = 0;
            foreach (Table_Motorbike TB in vsMotorbike)
                if (max < TB.ID) max = TB.ID;
            return ++max;
        }

        private void horsepowerTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void mileageTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void priceTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',')
                e.Handled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void modelTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
