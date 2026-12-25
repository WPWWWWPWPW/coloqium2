using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace coloqium
{
    public partial class FormMain : Form
    {

        private readonly (string Text, string[] Options, int Correct)[] _questions =
        {
    ("Сколько планет в Солнечной системе?", new[] { "7", "9", "8" }, 2),
    ("Столица России?", new[] { "Москва", "Санкт-Петербург", "Казань" }, 0),
    ("Какой элемент обозначается как O?", new[] { "Золото", "Кислород", "Водород" }, 1),
    ("Сколько дней в неделе?", new[] { "5", "7", "10" }, 1),
    ("Сколько дней в високосном году?", new[] { "365", "364", "366" }, 2)
        };
        private readonly List<bool> _answersHistory = new List<bool>();
        private int _currentIndex;
        private bool _isFinished;
        public FormMain()
        {
            InitializeComponent();
        }

        private void StartNewQuiz()
        {
            _currentIndex = 0;
            _isFinished = false;
            _answersHistory.Clear();

            listBoxResults.Items.Clear();
            checkBoxOnlyErrors.Checked = false;
            checkBoxOnlyErrors.Enabled = false;
        }

        private void ShowCurrentQuestion()
        {
            var current = _questions[_currentIndex];

            labelStatus.Text = $"Вопрос {_currentIndex + 1} из {_questions.Length}";
            labelQuestion.Text = current.Text;

            radioButton1.Text = current.Options[0];
            radioButton2.Text = current.Options[1];
            radioButton3.Text = current.Options[2];

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }
        private int GetSelectedOptionIndex()
        {
            if (radioButton1.Checked) return 0;
            if (radioButton2.Checked) return 1;
            if (radioButton3.Checked) return 2;
            return -1;
        }
        private void SetQuizControlsEnabled(bool enabled)
        {
            radioButton1.Enabled = enabled;
            radioButton2.Enabled = enabled;
            radioButton3.Enabled = enabled;
            buttonNext.Enabled = enabled;
        }
        private void FinishQuiz()
        {
            _isFinished = true;
            SetQuizControlsEnabled(false);
            checkBoxOnlyErrors.Enabled = true;

            int correctCount = _answersHistory.Count(x => x);
            labelStatus.Text = $"Тест завершён: {correctCount} из {_questions.Length}";

            RefreshResultsList();

            MessageBox.Show(
                $"Ваш результат: {correctCount} из {_questions.Length}.",
                "Результат",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        private void RefreshResultsList()
        {
            listBoxResults.Items.Clear();

            for (int i = 0; i < _answersHistory.Count; i++)
            {
                bool isCorrect = _answersHistory[i];

                if (checkBoxOnlyErrors.Checked && isCorrect)
                    continue;

                string resultText = isCorrect ? "Верно" : "Неверно";
                listBoxResults.Items.Add($"{i + 1}. {resultText}");
            }
        }
        private void AskAndRestart()
        {
            var answer = MessageBox.Show(
                "Вы уверены, что хотите начать заново?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer == DialogResult.Yes)
            {
                StartNewQuiz();
            }
        }
        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (_isFinished) return;

            int selectedIndex = GetSelectedOptionIndex();
            if (selectedIndex == -1)
            {
                MessageBox.Show("Выберите вариант ответа!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isCorrect = selectedIndex == _questions[_currentIndex].Correct;
            _answersHistory.Add(isCorrect);

            _currentIndex++;

            if (_currentIndex < _questions.Length)
            {
                ShowCurrentQuestion();
            }
            else
            {
                FinishQuiz();
            }
        }
        private void checkBoxOnlyErrors_CheckedChanged(object sender, EventArgs e)
        {
            if (_isFinished)
            {
                RefreshResultsList();
            }
        }
        private void buttonRestart_Click(object sender, EventArgs e)
        {
            AskAndRestart();
        }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Викторина (5 вопросов)\nФакультет МиКН СОГУ",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
    }
    


       







