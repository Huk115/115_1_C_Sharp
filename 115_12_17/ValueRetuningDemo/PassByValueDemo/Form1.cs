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

        private int ModifyValue(ref int value)
        {
            value *= 10;
            lblModifyingValue.Text = value.ToString();
            return value;
        }

        // 新增 txtOriginalValue_TextChanged 事件處理方法
        private void txtOriginalValue_TextChanged(object sender, EventArgs e)
        {
            // 可根據需求實作內容，這裡暫時不做任何處理
        }
    }
}
