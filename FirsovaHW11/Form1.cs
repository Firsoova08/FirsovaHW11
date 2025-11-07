using System;
using System.Windows.Forms;
namespace FirsovaHW11
{
    public partial class Form1 : Form
    {
        private List<string> words = new List<string>
        {
             "программирование", "компьютер", "алгоритм", "интерфейс",
            "переменная", "функция", "массив", "объект", "класс", "метод",
            "сервер", "клиент", "браузер", "приложение", "разработка"

        };
        private Random random = new Random();
        private int correctWords = 0;
        private int incorrectWords = 0;
        private string currentWord = "";
        public Form1()
        {
            InitializeComponent();
            StartGame();
            textBox1.KeyDown += TextBox_KeyDown; ;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void StartGame()
        {
            correctWords = 0;
            incorrectWords = 0;
            UpdateStatistics();
            Word();
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CheckAnswer();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void Word()
        {
            currentWord = words[random.Next(words.Count)];
            label4.Text = currentWord;
            textBox1.Text = "";
            textBox1.Focus();
        }
        private void CheckAnswer()
        {
            string userInput = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(userInput))
                return;

            if (userInput.ToLower() == currentWord.ToLower())
            {
                correctWords++;
            }
            else
            {
                incorrectWords++;
            }

            UpdateStatistics();
            Word();
        }

        private void UpdateStatistics()
        {
            label1.Text = $"Правильно: {correctWords}";
            label2.Text = $"Неправильно: {incorrectWords}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
