using System;
using System.Collections;
using System.IO;
using System.Windows.Forms;

namespace Var_6
{
    public partial class Form1 : Form
    {
        private SubjectIndex index;

        public Form1()
        {
            InitializeComponent();
            index = new SubjectIndex();
        }

        // Сформировать с клавиатуры 
        private void btnKeyboard_Click(object sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            string pagesStr = txtPages.Text.Trim();

            if (word == "")
            {
                MessageBox.Show("Введите слово!");
                return;
            }

            if (pagesStr == "")
            {
                MessageBox.Show("Введите страницы через запятую!");
                return;
            }

            string[] pagesArray = pagesStr.Split(',');
            ArrayList pages = new ArrayList();

            foreach (string p in pagesArray)
            {
                if (int.TryParse(p.Trim(), out int page))
                    pages.Add(page);
            }

            if (pages.Count >= 1 && pages.Count <= 10)
            {
                index.AddWord(word, pages);
                RefreshDisplay();
                txtWord.Clear();
                txtPages.Clear();
                MessageBox.Show("Слово добавлено!", "Успех");
            }
            else
            {
                MessageBox.Show("Нужно от 1 до 10 страниц!", "Ошибка");
            }
        }

        // Сформировать из файла
        private void btnFile_Click(object sender, EventArgs e)
        {
            string fileName = txtFileName.Text.Trim();

            if (fileName == "")
            {
                MessageBox.Show("Введите имя файла!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (File.Exists(fileName))
            {
                try
                {
                    index.CreateFromFile(fileName);
                    RefreshDisplay();
                    MessageBox.Show("Указатель загружен из файла: " + fileName, "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Файл не найден: " + fileName, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Показать всё
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            RefreshDisplay();
        }

        // Найти страницы для слова
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            if (word == "")
            {
                MessageBox.Show("Введите слово для поиска!");
                return;
            }

            string pages = index.GetPagesByWord(word);
            if (pages != null)
            {
                MessageBox.Show($"Слово \"{word}\" на страницах: {pages}");
            }
            else
            {
                MessageBox.Show("Слово не найдено!");
            }
        }

        // Удалить слово
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            if (word == "")
            {
                MessageBox.Show("Введите слово для удаления!");
                return;
            }

            if (index.RemoveWord(word))
            {
                MessageBox.Show("Слово удалено!");
                RefreshDisplay();
                txtWord.Clear();
            }
            else
            {
                MessageBox.Show("Слово не найдено!");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RefreshDisplay()
        {
            lstOutput.Items.Clear();
            string[] lines = index.GetDisplayLines();
            lstOutput.Items.AddRange(lines);
        }

        private void txtWord_TextChanged(object sender, EventArgs e) { }
        private void lstOutput_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}