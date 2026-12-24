using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lottery_Numbers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            int[] lotteryNumbers = new int[5];
            Label[] showLabels = new Label[5] { firstLabel, secondLabel, thirdLabel, fourthLabel, fifthLabel };
            Random rand = new Random();
            for (int i = 0; i < lotteryNumbers.Length; i++)
            {
                {
                    lotteryNumbers[i] = rand.Next(1, 50);
                }

                //Array.Sort(lotteryNumbers);

                for (int j = 0; j < i; j++)
                {
                    if (lotteryNumbers[i] == lotteryNumbers[j])
                    {
                        i--;
                        break;
                    }
                }
                {
                    showLabels[i].Text = lotteryNumbers[i].ToString();
                }
            }
        }



        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
