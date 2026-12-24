using System;
using System.Windows.Forms;

namespace Test_Average
{
    public partial class Form1 : Form
    {
        private readonly int[] scores = { 78, 85, 92, 88, 95 };

        public Form1()
        {
            InitializeComponent();
        }

        // 計算所有分數的平均值。
        private double Average(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            int total = 0;

            foreach (int number in numbers)
            {
                total += number;
            }

            return (double)total / numbers.Length;
        }

        // 找出最高分。
        private int Highest(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            int highest = numbers[0];

            foreach (int number in numbers)
            {
                if (number > highest)
                {
                    highest = number;
                }
            }

            return highest;
        }

        // 找出最低分。
        private int Lowest(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                return 0;
            }

            int lowest = numbers[0];

            foreach (int number in numbers)
            {
                if (number < lowest)
                {
                    lowest = number;
                }
            }

            return lowest;
        }

        // 顯示分數並計算統計結果。
        private void getScoresButton_Click(object sender, EventArgs e)
        {
            if (scores.Length == 0)
            {
                MessageBox.Show(
                    "目前沒有可顯示的測驗分數。",
                    "提示",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            testScoresListBox.Items.Clear();

            foreach (int score in scores)
            {
                testScoresListBox.Items.Add(score);
            }

            highScoreLabel.Text = Highest(scores).ToString();
            lowScoreLabel.Text = Lowest(scores).ToString();
            averageScoreLabel.Text = Average(scores).ToString("F1");
        }

        // 關閉程式。
        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
