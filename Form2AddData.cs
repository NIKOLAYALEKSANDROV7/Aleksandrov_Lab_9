using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aleksandrov_Lab_9.NewFolder;

namespace Aleksandrov_Lab_9
{
    public partial class Form2AddData : Form
    {
        public Form2AddData()
        {
            InitializeComponent();
        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(nameTextBox.Text) || String.IsNullOrWhiteSpace(group_TextBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Не задан файл с фотографией!");
                return;
            }

            //создаём экземпляр модели для работы с БД
            ModelEF model = new ModelEF();
            // создаем новый объект класса Student
            Student student = new Student();
            // задаем свойства нового объекта
            student.Name = nameTextBox.Text;
            student.Group_ = group_TextBox.Text;
            // создаем массив байтов, из свойства Image PictureBox и
            // при помощи класса ImageConverter и метода ConvertTo()
            byte[] bImg = (byte[])new ImageConverter().ConvertTo(pictureBox1.Image, typeof(byte[]));
            // присваиваем свойству изображение в формате byte[]
            student.Photo = bImg;
            // добавляем новый объект к коллекции
            model.Student.Add(student);
            try
            {
                //сохраняем данные
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Сохранено");
            //присваиваем поля пустые значения
            nameTextBox.Text = "";
            group_TextBox.Text = "";
            pictureBox1.Image = null;
        }

        private void Back_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();//класс который открывает окно для работы с файлами
            ofd.Title = "Выберите фото сотрудника";//задаём заголовок окна
            ofd.Filter = "Файлы JPG, PNG|*.jpg;*.png|Все файлы (*.*)|*.*";// задаём фильтр для отображаемых файлов
            if (ofd.ShowDialog() == DialogResult.OK)//если нажали OK
                pictureBox1.Image = Image.FromFile(ofd.FileName);//показываем выбранный файл в pictureBox1
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
