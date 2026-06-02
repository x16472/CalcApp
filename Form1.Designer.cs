namespace WinFormsApp1
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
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
            tabControl1 = new TabControl();
            calc_page1 = new TabPage();
            calc_page2 = new TabPage();
            groupBox_clasic = new GroupBox();
            div_radioButton = new RadioButton();
            mul_radioButton = new RadioButton();
            min_radioButton = new RadioButton();
            add_radioButton = new RadioButton();
            summit_button = new Button();
            tabControl1.SuspendLayout();
            calc_page1.SuspendLayout();
            calc_page2.SuspendLayout();
            groupBox_clasic.SuspendLayout();
            SuspendLayout();
            // 
            // val1
            // 
            val1.Location = new Point(16, 12);
            val1.Name = "val1";
            val1.Size = new Size(336, 23);
            val1.TabIndex = 0;
            // 
            // val2
            // 
            val2.Location = new Point(16, 41);
            val2.Name = "val2";
            val2.Size = new Size(336, 23);
            val2.TabIndex = 1;
            // 
            // add_Button
            // 
            add_Button.Location = new Point(6, 6);
            add_Button.Name = "add_Button";
            add_Button.Size = new Size(75, 23);
            add_Button.TabIndex = 2;
            add_Button.Text = "加法";
            add_Button.UseVisualStyleBackColor = true;
            add_Button.Click += add_Button_Click;
            // 
            // min_Button
            // 
            min_Button.Location = new Point(87, 6);
            min_Button.Name = "min_Button";
            min_Button.Size = new Size(75, 23);
            min_Button.TabIndex = 3;
            min_Button.Text = "減法";
            min_Button.UseVisualStyleBackColor = true;
            min_Button.Click += min_Button_Click;
            // 
            // mul_Button
            // 
            mul_Button.Location = new Point(168, 6);
            mul_Button.Name = "mul_Button";
            mul_Button.Size = new Size(75, 23);
            mul_Button.TabIndex = 4;
            mul_Button.Text = "乘法";
            mul_Button.UseVisualStyleBackColor = true;
            mul_Button.Click += mul_Button_Click;
            // 
            // div_Button
            // 
            div_Button.Location = new Point(249, 6);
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
            result_Label.Location = new Point(12, 344);
            result_Label.Name = "result_Label";
            result_Label.Size = new Size(67, 24);
            result_Label.TabIndex = 6;
            result_Label.Text = "結果：";
            // 
            // res_text
            // 
            res_text.Location = new Point(12, 375);
            res_text.Name = "res_text";
            res_text.ReadOnly = true;
            res_text.Size = new Size(340, 23);
            res_text.TabIndex = 7;
            // 
            // eql_Button
            // 
            eql_Button.Location = new Point(6, 35);
            eql_Button.Name = "eql_Button";
            eql_Button.Size = new Size(75, 23);
            eql_Button.TabIndex = 8;
            eql_Button.Text = "相等?";
            eql_Button.UseVisualStyleBackColor = true;
            eql_Button.Click += eql_Button_Click;
            // 
            // noteql_Button
            // 
            noteql_Button.Location = new Point(87, 35);
            noteql_Button.Name = "noteql_Button";
            noteql_Button.Size = new Size(75, 23);
            noteql_Button.TabIndex = 9;
            noteql_Button.Text = "不相等?";
            noteql_Button.UseVisualStyleBackColor = true;
            noteql_Button.Click += noteql_Button_Click;
            // 
            // bigger_Button
            // 
            bigger_Button.Location = new Point(168, 35);
            bigger_Button.Name = "bigger_Button";
            bigger_Button.Size = new Size(75, 23);
            bigger_Button.TabIndex = 10;
            bigger_Button.Text = "大於?";
            bigger_Button.UseVisualStyleBackColor = true;
            bigger_Button.Click += bigger_Button_Click;
            // 
            // smaller_Button
            // 
            smaller_Button.Location = new Point(249, 35);
            smaller_Button.Name = "smaller_Button";
            smaller_Button.Size = new Size(75, 23);
            smaller_Button.TabIndex = 11;
            smaller_Button.Text = "小於?";
            smaller_Button.UseVisualStyleBackColor = true;
            smaller_Button.Click += smaller_Button_Click;
            // 
            // clear_Button
            // 
            clear_Button.Location = new Point(12, 404);
            clear_Button.Name = "clear_Button";
            clear_Button.Size = new Size(340, 23);
            clear_Button.TabIndex = 12;
            clear_Button.Text = "清除已輸入數值";
            clear_Button.UseVisualStyleBackColor = true;
            clear_Button.Click += clear_Button_Click;
            // 
            // percent_Button
            // 
            percent_Button.Location = new Point(6, 64);
            percent_Button.Name = "percent_Button";
            percent_Button.Size = new Size(75, 23);
            percent_Button.TabIndex = 13;
            percent_Button.Text = "百分比占比";
            percent_Button.UseVisualStyleBackColor = true;
            percent_Button.Click += percent_Button_Click;
            // 
            // modulo_Button
            // 
            modulo_Button.Location = new Point(87, 64);
            modulo_Button.Name = "modulo_Button";
            modulo_Button.Size = new Size(75, 23);
            modulo_Button.TabIndex = 14;
            modulo_Button.Text = "取商數餘數";
            modulo_Button.UseVisualStyleBackColor = true;
            modulo_Button.Click += modulo_Button_Click;
            // 
            // pow_Button
            // 
            pow_Button.Location = new Point(168, 64);
            pow_Button.Name = "pow_Button";
            pow_Button.Size = new Size(75, 23);
            pow_Button.TabIndex = 15;
            pow_Button.Text = "次方與冪";
            pow_Button.UseVisualStyleBackColor = true;
            pow_Button.Click += pow_Button_Click;
            // 
            // gcd_lcm_Button
            // 
            gcd_lcm_Button.Location = new Point(6, 93);
            gcd_lcm_Button.Name = "gcd_lcm_Button";
            gcd_lcm_Button.Size = new Size(156, 23);
            gcd_lcm_Button.TabIndex = 16;
            gcd_lcm_Button.Text = "最大公因數 與 最小公倍數";
            gcd_lcm_Button.UseVisualStyleBackColor = true;
            gcd_lcm_Button.Click += gcd_lcm_Button_Click;
            // 
            // baseConvert_Button
            // 
            baseConvert_Button.Location = new Point(249, 64);
            baseConvert_Button.Name = "baseConvert_Button";
            baseConvert_Button.Size = new Size(75, 23);
            baseConvert_Button.TabIndex = 17;
            baseConvert_Button.Text = "進制轉換";
            baseConvert_Button.UseVisualStyleBackColor = true;
            baseConvert_Button.Click += baseConvert_Button_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(calc_page1);
            tabControl1.Controls.Add(calc_page2);
            tabControl1.Location = new Point(12, 70);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(344, 275);
            tabControl1.TabIndex = 18;
            tabControl1.Click += tabControl1_Click;
            // 
            // calc_page1
            // 
            calc_page1.Controls.Add(add_Button);
            calc_page1.Controls.Add(baseConvert_Button);
            calc_page1.Controls.Add(min_Button);
            calc_page1.Controls.Add(gcd_lcm_Button);
            calc_page1.Controls.Add(mul_Button);
            calc_page1.Controls.Add(pow_Button);
            calc_page1.Controls.Add(div_Button);
            calc_page1.Controls.Add(modulo_Button);
            calc_page1.Controls.Add(eql_Button);
            calc_page1.Controls.Add(percent_Button);
            calc_page1.Controls.Add(noteql_Button);
            calc_page1.Controls.Add(bigger_Button);
            calc_page1.Controls.Add(smaller_Button);
            calc_page1.Location = new Point(4, 24);
            calc_page1.Name = "calc_page1";
            calc_page1.Padding = new Padding(3);
            calc_page1.Size = new Size(336, 247);
            calc_page1.TabIndex = 0;
            calc_page1.Text = "分頁1";
            calc_page1.UseVisualStyleBackColor = true;
            // 
            // calc_page2
            // 
            calc_page2.Controls.Add(groupBox_clasic);
            calc_page2.Location = new Point(4, 24);
            calc_page2.Name = "calc_page2";
            calc_page2.Padding = new Padding(3);
            calc_page2.Size = new Size(336, 247);
            calc_page2.TabIndex = 1;
            calc_page2.Text = "分頁2";
            calc_page2.UseVisualStyleBackColor = true;
            // 
            // groupBox_clasic
            // 
            groupBox_clasic.Controls.Add(div_radioButton);
            groupBox_clasic.Controls.Add(mul_radioButton);
            groupBox_clasic.Controls.Add(min_radioButton);
            groupBox_clasic.Controls.Add(add_radioButton);
            groupBox_clasic.Location = new Point(6, 6);
            groupBox_clasic.Name = "groupBox_clasic";
            groupBox_clasic.Size = new Size(151, 235);
            groupBox_clasic.TabIndex = 0;
            groupBox_clasic.TabStop = false;
            groupBox_clasic.Text = "基本";
            // 
            // div_radioButton
            // 
            div_radioButton.AutoSize = true;
            div_radioButton.Location = new Point(6, 97);
            div_radioButton.Name = "div_radioButton";
            div_radioButton.Size = new Size(49, 19);
            div_radioButton.TabIndex = 3;
            div_radioButton.TabStop = true;
            div_radioButton.Text = "除法";
            div_radioButton.UseVisualStyleBackColor = true;
            // 
            // mul_radioButton
            // 
            mul_radioButton.AutoSize = true;
            mul_radioButton.Location = new Point(6, 72);
            mul_radioButton.Name = "mul_radioButton";
            mul_radioButton.Size = new Size(49, 19);
            mul_radioButton.TabIndex = 2;
            mul_radioButton.TabStop = true;
            mul_radioButton.Text = "乘法";
            mul_radioButton.UseVisualStyleBackColor = true;
            // 
            // min_radioButton
            // 
            min_radioButton.AutoSize = true;
            min_radioButton.Location = new Point(6, 47);
            min_radioButton.Name = "min_radioButton";
            min_radioButton.Size = new Size(49, 19);
            min_radioButton.TabIndex = 1;
            min_radioButton.TabStop = true;
            min_radioButton.Text = "減法";
            min_radioButton.UseVisualStyleBackColor = true;
            // 
            // add_radioButton
            // 
            add_radioButton.AutoSize = true;
            add_radioButton.Location = new Point(6, 22);
            add_radioButton.Name = "add_radioButton";
            add_radioButton.Size = new Size(49, 19);
            add_radioButton.TabIndex = 0;
            add_radioButton.TabStop = true;
            add_radioButton.Text = "加法";
            add_radioButton.UseVisualStyleBackColor = true;
            // 
            // summit_button
            // 
            summit_button.Location = new Point(277, 344);
            summit_button.Name = "summit_button";
            summit_button.Size = new Size(75, 23);
            summit_button.TabIndex = 0;
            summit_button.Text = "總數";
            summit_button.UseVisualStyleBackColor = true;
            summit_button.Click += summit_button_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(367, 439);
            Controls.Add(summit_button);
            Controls.Add(tabControl1);
            Controls.Add(clear_Button);
            Controls.Add(res_text);
            Controls.Add(result_Label);
            Controls.Add(val2);
            Controls.Add(val1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "簡易數值計算機";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            calc_page1.ResumeLayout(false);
            calc_page2.ResumeLayout(false);
            groupBox_clasic.ResumeLayout(false);
            groupBox_clasic.PerformLayout();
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
        private TabControl tabControl1;
        private TabPage calc_page1;
        private TabPage calc_page2;
        private Button summit_button;
        private GroupBox groupBox_clasic;
        private RadioButton add_radioButton;
        private RadioButton min_radioButton;
        private RadioButton div_radioButton;
        private RadioButton mul_radioButton;
    }
}
