namespace WinFormsApp1
{
    partial class CalcApp
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalcApp));
            val1 = new TextBox();
            val2 = new TextBox();
            add_Button = new Button();
            min_Button = new Button();
            mul_Button = new Button();
            div_Button = new Button();
            result_Label = new Label();
            res_text = new TextBox();
            eql_Button = new Button();
            noteql_Button = new Button();
            bigger_Button = new Button();
            smaller_Button = new Button();
            clear_Button = new Button();
            percent_Button = new Button();
            modulo_Button = new Button();
            pow_Button = new Button();
            gcd_lcm_Button = new Button();
            baseConvert_Button = new Button();
            SuspendLayout();
            // 
            // val1
            // 
            val1.Location = new Point(16, 12);
            val1.Name = "val1";
            val1.Size = new Size(318, 23);
            val1.TabIndex = 0;
            // 
            // val2
            // 
            val2.Location = new Point(16, 41);
            val2.Name = "val2";
            val2.Size = new Size(318, 23);
            val2.TabIndex = 1;
            // 
            // add_Button
            // 
            add_Button.Location = new Point(16, 70);
            add_Button.Name = "add_Button";
            add_Button.Size = new Size(75, 23);
            add_Button.TabIndex = 2;
            add_Button.Text = "加法";
            add_Button.UseVisualStyleBackColor = true;
            add_Button.Click += add_Button_Click;
            // 
            // min_Button
            // 
            min_Button.Location = new Point(97, 70);
            min_Button.Name = "min_Button";
            min_Button.Size = new Size(75, 23);
            min_Button.TabIndex = 3;
            min_Button.Text = "減法";
            min_Button.UseVisualStyleBackColor = true;
            min_Button.Click += min_Button_Click;
            // 
            // mul_Button
            // 
            mul_Button.Location = new Point(178, 70);
            mul_Button.Name = "mul_Button";
            mul_Button.Size = new Size(75, 23);
            mul_Button.TabIndex = 4;
            mul_Button.Text = "乘法";
            mul_Button.UseVisualStyleBackColor = true;
            mul_Button.Click += mul_Button_Click;
            // 
            // div_Button
            // 
            div_Button.Location = new Point(259, 70);
            div_Button.Name = "div_Button";
            div_Button.Size = new Size(75, 23);
            div_Button.TabIndex = 5;
            div_Button.Text = "除法";
            div_Button.UseVisualStyleBackColor = true;
            div_Button.Click += div_Button_Click;
            // 
            // result_Label
            // 
            result_Label.AutoSize = true;
            result_Label.Font = new Font("Microsoft JhengHei UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            result_Label.Location = new Point(16, 183);
            result_Label.Name = "result_Label";
            result_Label.Size = new Size(67, 24);
            result_Label.TabIndex = 6;
            result_Label.Text = "結果：";
            // 
            // res_text
            // 
            res_text.Location = new Point(16, 214);
            res_text.Name = "res_text";
            res_text.ReadOnly = true;
            res_text.Size = new Size(322, 23);
            res_text.TabIndex = 7;
            // 
            // eql_Button
            // 
            eql_Button.Location = new Point(16, 99);
            eql_Button.Name = "eql_Button";
            eql_Button.Size = new Size(75, 23);
            eql_Button.TabIndex = 8;
            eql_Button.Text = "相等?";
            eql_Button.UseVisualStyleBackColor = true;
            eql_Button.Click += eql_Button_Click;
            // 
            // noteql_Button
            // 
            noteql_Button.Location = new Point(97, 99);
            noteql_Button.Name = "noteql_Button";
            noteql_Button.Size = new Size(75, 23);
            noteql_Button.TabIndex = 9;
            noteql_Button.Text = "不相等?";
            noteql_Button.UseVisualStyleBackColor = true;
            noteql_Button.Click += noteql_Button_Click;
            // 
            // bigger_Button
            // 
            bigger_Button.Location = new Point(178, 99);
            bigger_Button.Name = "bigger_Button";
            bigger_Button.Size = new Size(75, 23);
            bigger_Button.TabIndex = 10;
            bigger_Button.Text = "大於?";
            bigger_Button.UseVisualStyleBackColor = true;
            bigger_Button.Click += bigger_Button_Click;
            // 
            // smaller_Button
            // 
            smaller_Button.Location = new Point(259, 99);
            smaller_Button.Name = "smaller_Button";
            smaller_Button.Size = new Size(75, 23);
            smaller_Button.TabIndex = 11;
            smaller_Button.Text = "小於?";
            smaller_Button.UseVisualStyleBackColor = true;
            smaller_Button.Click += smaller_Button_Click;
            // 
            // clear_Button
            // 
            clear_Button.Location = new Point(16, 243);
            clear_Button.Name = "clear_Button";
            clear_Button.Size = new Size(322, 23);
            clear_Button.TabIndex = 12;
            clear_Button.Text = "清除已輸入數值";
            clear_Button.UseVisualStyleBackColor = true;
            clear_Button.Click += clear_Button_Click;
            // 
            // percent_Button
            // 
            percent_Button.Location = new Point(16, 128);
            percent_Button.Name = "percent_Button";
            percent_Button.Size = new Size(75, 23);
            percent_Button.TabIndex = 13;
            percent_Button.Text = "百分比占比";
            percent_Button.UseVisualStyleBackColor = true;
            percent_Button.Click += percent_Button_Click;
            // 
            // modulo_Button
            // 
            modulo_Button.Location = new Point(97, 128);
            modulo_Button.Name = "modulo_Button";
            modulo_Button.Size = new Size(75, 23);
            modulo_Button.TabIndex = 14;
            modulo_Button.Text = "取商數餘數";
            modulo_Button.UseVisualStyleBackColor = true;
            modulo_Button.Click += modulo_Button_Click;
            // 
            // pow_Button
            // 
            pow_Button.Location = new Point(178, 128);
            pow_Button.Name = "pow_Button";
            pow_Button.Size = new Size(75, 23);
            pow_Button.TabIndex = 15;
            pow_Button.Text = "次方與冪";
            pow_Button.UseVisualStyleBackColor = true;
            pow_Button.Click += pow_Button_Click;
            // 
            // gcd_lcm_Button
            // 
            gcd_lcm_Button.Location = new Point(16, 157);
            gcd_lcm_Button.Name = "gcd_lcm_Button";
            gcd_lcm_Button.Size = new Size(156, 23);
            gcd_lcm_Button.TabIndex = 16;
            gcd_lcm_Button.Text = "最大公因數 與 最小公倍數";
            gcd_lcm_Button.UseVisualStyleBackColor = true;
            gcd_lcm_Button.Click += gcd_lcm_Button_Click;
            // 
            // baseConvert_Button
            // 
            baseConvert_Button.Location = new Point(259, 128);
            baseConvert_Button.Name = "baseConvert_Button";
            baseConvert_Button.Size = new Size(75, 23);
            baseConvert_Button.TabIndex = 17;
            baseConvert_Button.Text = "進制轉換";
            baseConvert_Button.UseVisualStyleBackColor = true;
            baseConvert_Button.Click += baseConvert_Button_Click;
            // 
            // CalcApp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(347, 274);
            Controls.Add(add_Button);
            Controls.Add(baseConvert_Button);
            Controls.Add(min_Button);
            Controls.Add(gcd_lcm_Button);
            Controls.Add(clear_Button);
            Controls.Add(mul_Button);
            Controls.Add(res_text);
            Controls.Add(pow_Button);
            Controls.Add(result_Label);
            Controls.Add(div_Button);
            Controls.Add(val2);
            Controls.Add(modulo_Button);
            Controls.Add(val1);
            Controls.Add(eql_Button);
            Controls.Add(smaller_Button);
            Controls.Add(percent_Button);
            Controls.Add(bigger_Button);
            Controls.Add(noteql_Button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "CalcApp";
            Text = "簡易數值計算機";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox val1;
        private TextBox val2;
        private Button add_Button;
        private Button min_Button;
        private Button mul_Button;
        private Button div_Button;
        private Label result_Label;
        private TextBox res_text;
        private Button eql_Button;
        private Button noteql_Button;
        private Button bigger_Button;
        private Button smaller_Button;
        private Button clear_Button;
        private Button percent_Button;
        private Button modulo_Button;
        private Button pow_Button;
        private Button gcd_lcm_Button;
        private Button baseConvert_Button;
    }
}
