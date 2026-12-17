using System;
using System.Windows.Forms;

namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int inputValue;

            if (int.TryParse(txtOriginalValue.Text, out inputValue))
            {
                ModifyValue(ref inputValue);
                lblModifiedValue.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private void ModifyValue(ref int value)
        {
            value *= 10;
            lblModifyingValue.Text = value.ToString();
        }
    }
}
