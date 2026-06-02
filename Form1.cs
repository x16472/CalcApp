using System;
using System.Globalization;
using System.Text;
using System.Windows.Forms;


namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void add_Button_Click(object sender, EventArgs e)
        {
            try
            {
                //把 val1 的文字，轉成數字，存進叫 num1 的盒子
                double num1 = Convert.ToInt32(val1.Text);
                //把 val2 的文字，轉成數字，存進叫 num2 的盒子
                double num2 = Convert.ToInt32(val2.Text);
                // 步驟 3：把兩個數字加起來，轉回文字，顯示出來
                res_text.Text = (num1 + num1).ToString();
            }
            catch (FormatException)
            {
                // 當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確的數字";
                return;

            }
            catch (Exception)
            {
                res_text.Text = "請輸入正確的數字";
            }
        }

        private void min_Button_Click(object sender, EventArgs e)
        {
            try
            {
                //把Val1 的文字，轉成數字，存進num1的臉面
                double num1 = Convert.ToInt32(val1.Text);
                //把Val2 的文字，轉成數字，存進num2的裡面
                double num2 = Convert.ToInt32(val2.Text);
                //把兩個數字加起來，轉回文字，再顯示出來
                res_text.Text = (num1 - num2).ToString();
            }
            catch (Exception) //try-catch判斷
            {
                res_text.Text = "請輸入正確的數字";
            }
        }

        private void mul_Button_Click(object sender, EventArgs e)
        {
            try
            {
                res_text.Text = (double.TryParse(val1.Text, out double num1) && double.TryParse(val2.Text, out double num2))
                  ? (num1 * num2).ToString() : "請輸入正確的數字";  //三元判斷式

            }
            catch (Exception) //try-catch判斷
            {
                res_text.Text = "請輸入正確的數字";
            }
        }

        private void div_Button_Click(object sender, EventArgs e)
        {
            try
            {
                //宣告浮點數變數
                double num1 = 0;
                double num2 = 0;
                //檢查輸入是否為合法數字，如果不是，直接顯示錯誤並收工 (return)
                if (!double.TryParse(val1.Text, out num1) || !double.TryParse(val2.Text, out num2))
                {
                    throw new FormatException();
                }
                // 驗證除數不能為零
                if (num2 == 0)
                {
                    throw new ArithmeticException();
                }
                double result = num1 / num2;
                //驗證結果輸出
                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    throw new ArithmeticException();
                }
                res_text.Text = result.ToString();
            }
            catch (FormatException)
            {
                //當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確的數字";
                return;
            }
            catch (ArithmeticException)
            {
                //這裡用catch抓到double除以0的非預期結果
                res_text.Text = "除數不能為零！計算無意義！";
                return;
            }
        }
        private static bool IsNearlyEqual(double a, double b, double epsilon = 1e-15)
        //靜態全域工具讓double比對到小數點最後15位
        {
            return Math.Abs(a - b) < epsilon;
        }
        private void eql_Button_Click(object sender, EventArgs e)
        {
            //res_Label.Text = (int.Parse(Val1.Text) == int.Parse(Val2.Text)) ? "是，兩數相同" : "否，兩數不同";
            try
            {
                if (double.TryParse(val1.Text, out double d1) && double.TryParse(val2.Text, out double d2))
                {
                    // 計算兩數相減的絕對值，只要差距誤差到小數點後15位，就判定為 true（相同）
                    res_text.Text = (Math.Abs(d1 - d2) < 1e-15) ? "是，兩數相同" : "否，兩數不同";
                }
                else
                {
                    res_text.Text = "請輸入有效的數字！";
                }
            }
            catch (FormatException)
            {
                //當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確的數字";
                return;
            }
            catch (ArithmeticException)
            {
                //這裡用 catch 抓到 double 除以 0 的非預期結果
                res_text.Text = "計算無意義或範圍無限大！";
                return;
            }
        }
        private void noteql_Button_Click(object sender, EventArgs e)
        {
            //res_Label.Text = (int.Parse(Val1.Text) != int.Parse(Val2.Text)) ? "是，兩數不同" : "否，兩數相同";
            try
            {
                double num1 = 0;
                double num2 = 0;
                //初步檢查：檢查輸入是否為合法數字，如果不是，直接顯示錯誤並提早下班 (return)
                if (!double.TryParse(val1.Text, out num1) || !double.TryParse(val2.Text, out num2))
                {
                    res_text.Text = "請輸入有效的數字！";
                    return; //發生錯誤，不往下執行
                }
                //通過檢查，放心地呼叫已寫好的靜態全域工具進行比對
                if (IsNearlyEqual(num1, num2))
                {
                    res_text.Text = "是，兩數不同";
                }
                else
                {
                    res_text.Text = "否，兩數相同";
                }
            }
            catch (FormatException)
            {
                //當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確數字！";
                return;
            }
            catch (ArithmeticException)
            {
                //這裡用 catch 抓到 double 除以 0 的非預期結果
                res_text.Text = "計算無意義或範圍無限大！";
                return;
            }
        }
        private void bigger_Button_Click(object sender, EventArgs e)
        {
            try
            {
                //res_Label.Text = (int.Parse(Val1.Text) > int.Parse(Val2.Text)) ? "是" : "否";
                bool isV1Valid = double.TryParse(val1.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double v1);
                bool isV2Valid = double.TryParse(val2.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double v2);
                //轉換為布林作處理
                if (isV1Valid && isV2Valid)
                {
                    res_text.Text = (v1 > v2) ? "是" : "否";
                }
                else
                {
                    throw new FormatException();
                }
            }
            catch (FormatException)
            {
                //當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確數字！";
                return;
            }
            catch (ArithmeticException)
            {
                //這裡用 catch 抓到 double 除以 0 的非預期結果
                res_text.Text = "計算無意義或範圍無限大！";
                return;
            }
        }

        private void smaller_Button_Click(object sender, EventArgs e)
        {
            //res_Label.Text = (int.Parse(Val1.Text) < int.Parse(Val2.Text)) ? "是" : "否";            
            try
            {
                bool isV1Valid = double.TryParse(val1.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double v1);
                bool isV2Valid = double.TryParse(val2.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double v2);
                //轉換為布林作處理
                if (isV1Valid && isV2Valid)
                {
                    res_text.Text = (v1 < v2) ? "是" : "否";
                }
                else
                {
                    res_text.Text = "請輸入正確的數字";
                }
            }
            catch (FormatException)
            {
                //當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確數字！";
                return;
            }
            catch (ArithmeticException)
            {
                //這裡用 catch 抓到 double 除以 0 的非預期結果
                res_text.Text = "計算無意義或範圍無限大！";
                return;
            }
        }

        private void clear_Button_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "您確定要執行此操作嗎？",
                "清除當前已輸入數值？",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2); //快顯預設使用否
            if (result == DialogResult.Yes)
            {
                //使用者按了是
                val1.Text = "";       // 清空第一個輸入框
                val2.Text = "";       // 清空第二個輸入框
                res_text.Text = "0"; // 讓結果標籤回到初始值 0 (或您設定的預設文字)
            }
            else
            {
                //使用者按了否
            }
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            string originalTitle = this.Text; //讀取預設標題
            //開場白佈置：顯示在視窗的標題列
            this.Text = "您的人工智障已上線";
            //使用者體驗優化：游標直接鎖定在第一個輸入框
            val1.Focus();
            //神奇魔法：讓這行程式碼在這裡 非同步暫停0.5秒（500毫秒）
            await Task.Delay(500);
            //0.5秒鐘一到，自動把標題換掉，完成功成身退！
            this.Text = originalTitle; //換回預設標題
        }

        private void percent_Button_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(val1.Text);
                double num2 = double.Parse(val2.Text);
                //檢查兩個欄位是否都輸入了正確數字
                if (!double.TryParse(val1.Text, out num1) || !double.TryParse(val2.Text, out num2))
                {
                    throw new FormatException();
                }
                if ((num1 == 0) && (num2 == 0)) //禁止輸入空值
                {
                    throw new ArithmeticException();
                }
                if (num2 == 0)  //為滿足0 除 5 = 0%，
                {
                    throw new ArithmeticException();
                }

                double result = (num1 / num2) * 100;  //部分量/全體*100=百分比
                string percent1 = num1.ToString() + "%";
                string percent2 = num2.ToString() + "%";
                string resultStr = result.ToString("F2") + "%"; //保留到小數點後兩位
                res_text.Text = $"在部分量{percent1}中，佔總數量{percent2}的比例為：{resultStr}";
            }
            catch (FormatException)
            {
                // 當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確的數字";
                return;
            }
            catch (ArithmeticException)
            {
                // 這裡用 catch 抓到 double 除以 0 的非預期結果
                res_text.Text = "不能為零！計算無意義！";
                return;
            }
        }
        private void modulo_Button_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(val1.Text);
                double num2 = double.Parse(val2.Text);
                if (num2 == 0)
                {
                    throw new ArithmeticException();
                }
                if (num2 != 0)
                {
                    // 1. 計算商數：將除法結果無條件捨去小數點（模擬整數除法）
                    double quotient = Math.Truncate(num1 / num2);
                    // 2. 計算餘數：被除數 扣掉 (商數 乘以 除數)
                    double remainder = num1 % num2;
                    // 3. 輸出結果（保持 double 格式）
                    res_text.Text = $"商: {quotient}, 餘數: {remainder}";
                }
            }
            catch (FormatException)
            {
                // 當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確的數字";
                return;
            }
            catch (ArithmeticException)
            {
                // 這裡用 catch 抓到 double 除以 0 的非預期結果
                res_text.Text = "除數不能為零！計算無意義！";
                return;
            }
        }
        private void baseConvert_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(val1.Text, out double d1) || !double.TryParse(val2.Text, out double d2))
                {
                    throw new FormatException();
                }
                //先轉換成long型別
                long num1 = (long)Math.Truncate(d1);
                long num2 = ~num1; //做位元反轉 (NOT)
                //在轉換字串型別
                string bin1 = Convert.ToString(num1, 2);  // 二進位
                string oct1 = Convert.ToString(num1, 8);  // 八進位
                string hex1 = Convert.ToString(num1, 16).ToUpper(); // 十六進位（轉大寫較美觀）
                string bin2 = Convert.ToString(num2, 2);
                string oct2 = Convert.ToString(num2, 8);
                string hex2 = Convert.ToString(num2, 16).ToUpper();

                //使用 \n 換行，將兩個數值的轉換結果清晰並列輸出
                string message = $"【數值一：原　數值{num1}】\n" +
                                 $"二進位: {bin1}\n" +
                                 $"八進位: {oct1}\n" +
                                 $"十六進位: 0x{hex1}\n\n" +
                                 $"【數值二：位元反轉{num2}】\n" +
                                 $"二進位: {bin2}\n" +
                                 $"八進位: {oct2}\n" +
                                 $"十六進位: 0x{hex2}";
                //使用快顯輸出
                MessageBox.Show(message, "進制轉換結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                // 當使用者輸入字母、符號、留白時，會被這裡攔截
                res_text.Text = "請輸入正確的數字";
                return;
            }
        }
        private void pow_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(val1.Text, out double d1) || !double.TryParse(val2.Text, out double d2))
                {
                    throw new FormatException();
                }
                long num1 = (long)Math.Truncate(d1);
                long num2 = (long)Math.Truncate(d2);
                if (num2 < 0)
                {
                    throw new ArithmeticException();
                }
                if (num2 == 0)
                {
                    res_text.Text = "任何數的 0 次方都是 1";  //任何數的 0 次方都是 1
                }
                else if (num2 == 1)
                {
                    long result = num1;
                    res_text.Text = $"任何數的 1 次方都是它自己：{result}"; //任何數的 1 次方都是它自己
                }
                else
                {
                    checked
                    {
                        long resultPow = (long)Math.Pow(num1, num2);
                        res_text.Text = $"{num1}的{num2}次方={resultPow}";
                    }
                }

            }
            catch (FormatException)
            {
                res_text.Text = "請輸入正確的數字";
            }
            catch (OverflowException)
            {
                res_text.Text = "請勿輸入過大的數值";
            }
            catch (ArithmeticException)
            {
                res_text.Text = "指數不能為負數";
            }
        }
        private long CalculateGCD(long a, long b)
        {
            while (b != 0) //整除到沒有餘數為止
            {
                long temp = b; //短除法
                b = a % b;
                a = temp;
            }
            return a;
        }
        private void gcd_lcm_Button_Click(object sender, EventArgs e)
        {
            try
            {
                long num1 = long.Parse(val1.Text);
                long num2 = long.Parse(val2.Text);
                if (!double.TryParse(val1.Text, out double d1) || !double.TryParse(val2.Text, out double d2))
                {
                    throw new FormatException();
                }
                //呼叫方法計算 GCD 與 LCM
                long gcd = CalculateGCD(Math.Abs(num1), Math.Abs(num2)); //取絕對值
                long lcm = (Math.Abs(num1) / gcd) * Math.Abs(num2); // 先除後乘防止數值溢位
                res_text.Text = $"最大公因數是{gcd}，最小公倍數是{lcm}";
            }
            catch (FormatException)
            {
                res_text.Text = "請輸入正確數字";
            }
            catch (OverflowException)
            {
                res_text.Text = "請勿輸入過大的數值";
            }
            catch (ArithmeticException)
            {
                res_text.Text = "不能為零！計算無意義！";
            }
            catch (Exception ex)
            {
                res_text.Text = $"發生預期之外的錯誤\n錯誤訊息：{ex.Message}";
            }
        }
        private void tabControl1_Click(object sender, EventArgs e)
        {
            res_text.Text = "";//清除資料
        }

        private void summit_button_Click(object sender, EventArgs e)
        {
            if (add_radioButton.Checked)
            {
                try
                {
                    //把 val1 的文字，轉成數字，存進叫 num1 的盒子
                    double num1 = Convert.ToInt32(val1.Text);
                    //把 val2 的文字，轉成數字，存進叫 num2 的盒子
                    double num2 = Convert.ToInt32(val2.Text);
                    // 步驟 3：把兩個數字加起來，轉回文字，顯示出來
                    res_text.Text = (num1 + num1).ToString();
                }
                catch (FormatException)
                {
                    // 當使用者輸入字母、符號、留白時，會被這裡攔截
                    res_text.Text = "請輸入正確的數字";
                    return;
                }
                catch (Exception)
                {
                    res_text.Text = "請輸入正確的數字";
                }
            }
            if (min_radioButton.Checked)
            {
                try
                {
                    //把Val1 的文字，轉成數字，存進num1的臉面
                    double num1 = Convert.ToInt32(val1.Text);
                    //把Val2 的文字，轉成數字，存進num2的裡面
                    double num2 = Convert.ToInt32(val2.Text);
                    //把兩個數字加起來，轉回文字，再顯示出來
                    res_text.Text = (num1 - num2).ToString();
                }
                catch (Exception) //try-catch判斷
                {
                    res_text.Text = "請輸入正確的數字";
                }
            }
            if (mul_radioButton.Checked)
            {
                try
                {
                    res_text.Text = (double.TryParse(val1.Text, out double num1) && double.TryParse(val2.Text, out double num2))
                      ? (num1 * num2).ToString() : "請輸入正確的數字";  //三元判斷式
                }
                catch (Exception) //try-catch判斷
                {
                    res_text.Text = "請輸入正確的數字";
                }
            }
            if (div_radioButton.Checked)
            {
                try
                {
                    //宣告浮點數變數
                    double num1 = 0;
                    double num2 = 0;
                    //檢查輸入是否為合法數字，如果不是，直接顯示錯誤並收工 (return)
                    if (!double.TryParse(val1.Text, out num1) || !double.TryParse(val2.Text, out num2))
                    {
                        throw new FormatException();
                    }
                    // 驗證除數不能為零
                    if (num2 == 0)
                    {
                        throw new ArithmeticException();
                    }
                    double result = num1 / num2;
                    //驗證結果輸出
                    if (double.IsNaN(result) || double.IsInfinity(result))
                    {
                        throw new ArithmeticException();
                    }
                    res_text.Text = result.ToString();
                }
                catch (FormatException)
                {
                    //當使用者輸入字母、符號、留白時，會被這裡攔截
                    res_text.Text = "請輸入正確的數字";
                    return;
                }
                catch (ArithmeticException)
                {
                    //這裡用catch抓到double除以0的非預期結果
                    res_text.Text = "除數不能為零！計算無意義！";
                    return;
                }
            }

        }
    }
}
