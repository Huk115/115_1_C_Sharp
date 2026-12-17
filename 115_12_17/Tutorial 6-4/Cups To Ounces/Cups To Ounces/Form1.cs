using System;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 換算按鈕事件：將杯數轉換為液量盎司
        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups;

            // 嘗試使用者輸入的杯數轉換為 double 型別
            if (double.TryParse(cupsTextBox.Text, out cups))
            {
                double ounces = Cups_To_Ounces(cups);

                // 顯示換算結果
                ouncesLabel.Text = ounces.ToString("F2");
            }
            else
            {
                // 輸入無效時，顯示錯誤訊息
                MessageBox.Show(
                    "請輸入有效的杯數。",
                    "輸入錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // 換算方法：將杯數轉換為液量盎司
        private double Cups_To_Ounces(double cups)
        {
            // 1 杯 = 8 液量盎司
            return cups * 8;
        }

        // 離開按鈕事件：關閉目前視窗
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }
    }
}
