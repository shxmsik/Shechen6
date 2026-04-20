using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Shechen6.DB;

namespace Shechen6
{
    public partial class Form1AddUsers: Form
    {
        public Form1AddUsers()
        {
            InitializeComponent();
        }
        ModelEF model = new ModelEF();
        private void LoadData()
        {
            dataGridView1.DataSource = model.UsersHash.ToList();
            dataGridView1.Refresh();
        }
        private void Form1AddUsers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
            string.IsNullOrWhiteSpace(textBox2.Text) ||
            string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            UsersHash newUser = new UsersHash();
            newUser.Login = textBox1.Text.Trim();
            newUser.Password = SHA256Builder.ConvertToHash(textBox2.Text);
            newUser.FirstName = textBox3.Text.Trim();

            try
            {
                // Добавляем пользователя в базу данных
                model.UsersHash.Add(newUser);
                model.SaveChanges();

                // Очищаем поля ввода
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";

                // Обновляем таблицу
                LoadData();

                MessageBox.Show("Данные успешно добавлены", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении данных: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormAuthorization form = new FormAuthorization(); // другое имя переменной
            form.ShowDialog();

        }
    }
}
