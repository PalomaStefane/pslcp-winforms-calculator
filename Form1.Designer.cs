namespace Exemplo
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
            components = new System.ComponentModel.Container();
            inputTextX = new TextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            labelTitle = new Label();
            labelOutput = new Label();
            errorProvider1 = new ErrorProvider(components);
            inputTextY = new TextBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // inputTextX
            // 
            inputTextX.Location = new Point(78, 85);
            inputTextX.Name = "inputTextX";
            inputTextX.Size = new Size(187, 31);
            inputTextX.TabIndex = 2;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = Color.Coral;
            labelTitle.Location = new Point(27, 20);
            labelTitle.MaximumSize = new Size(300, 65);
            labelTitle.MinimumSize = new Size(300, 65);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(300, 65);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Calculator";
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.BackColor = Color.FromArgb(40, 42, 54);
            labelOutput.ForeColor = Color.White;
            labelOutput.Location = new Point(392, 41);
            labelOutput.MaximumSize = new Size(400, 350);
            labelOutput.MinimumSize = new Size(400, 350);
            labelOutput.Name = "labelOutput";
            labelOutput.Padding = new Padding(10);
            labelOutput.Size = new Size(400, 350);
            labelOutput.TabIndex = 4;
            labelOutput.Text = "...";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // inputTextY
            // 
            inputTextY.Location = new Point(78, 157);
            inputTextY.Name = "inputTextY";
            inputTextY.Size = new Size(187, 31);
            inputTextY.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(26, 85);
            label1.Name = "label1";
            label1.Size = new Size(23, 25);
            label1.TabIndex = 5;
            label1.Text = "X";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Flat;
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(27, 157);
            label2.Name = "label2";
            label2.Size = new Size(22, 25);
            label2.TabIndex = 6;
            label2.Text = "Y";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(26, 216);
            button1.Name = "button1";
            button1.Size = new Size(96, 55);
            button1.TabIndex = 15;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 128, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(26, 287);
            button2.Name = "button2";
            button2.Size = new Size(96, 55);
            button2.TabIndex = 15;
            button2.Text = "/";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 128, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(26, 357);
            button3.Name = "button3";
            button3.Size = new Size(96, 55);
            button3.TabIndex = 15;
            button3.Text = "%";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 128, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(143, 216);
            button4.Name = "button4";
            button4.Size = new Size(96, 55);
            button4.TabIndex = 15;
            button4.Text = "-";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(255, 128, 0);
            button5.ForeColor = Color.White;
            button5.Location = new Point(143, 287);
            button5.Name = "button5";
            button5.Size = new Size(96, 55);
            button5.TabIndex = 15;
            button5.Text = "x²";
            button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(255, 128, 0);
            button6.ForeColor = Color.White;
            button6.Location = new Point(143, 357);
            button6.Name = "button6";
            button6.Size = new Size(96, 55);
            button6.TabIndex = 15;
            button6.Text = "0101";
            button6.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(255, 128, 0);
            button7.ForeColor = Color.White;
            button7.Location = new Point(254, 216);
            button7.Name = "button7";
            button7.Size = new Size(96, 55);
            button7.TabIndex = 15;
            button7.Text = "*";
            button7.UseVisualStyleBackColor = false;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(255, 128, 0);
            button8.ForeColor = Color.White;
            button8.Location = new Point(254, 287);
            button8.Name = "button8";
            button8.Size = new Size(96, 55);
            button8.TabIndex = 15;
            button8.Text = "\r\n√";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(255, 128, 0);
            button9.ForeColor = Color.White;
            button9.Location = new Point(254, 357);
            button9.Name = "button9";
            button9.Size = new Size(96, 55);
            button9.TabIndex = 15;
            button9.Text = "x^y";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(62, 83, 102);
            ClientSize = new Size(804, 450);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(inputTextY);
            Controls.Add(labelOutput);
            Controls.Add(labelTitle);
            Controls.Add(inputTextX);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AB";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox inputTextX;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label labelTitle;
        private Label labelOutput;
        private ErrorProvider errorProvider1;
        private TextBox inputTextY;
        private Label label1;
        private Label label2;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}
