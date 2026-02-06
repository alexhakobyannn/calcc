namespace Calc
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
            txDisplay = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            btOne = new Button();
            button18 = new Button();
            button19 = new Button();
            btPlus = new Button();
            btRevers = new Button();
            button22 = new Button();
            btDecimalSeparator = new Button();
            button24 = new Button();
            SuspendLayout();
            // 
            // txDisplay
            // 
            txDisplay.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            txDisplay.Location = new Point(12, 12);
            txDisplay.Multiline = true;
            txDisplay.Name = "txDisplay";
            txDisplay.ReadOnly = true;
            txDisplay.Size = new Size(325, 47);
            txDisplay.TabIndex = 0;
            txDisplay.Text = "0";
            txDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button1.Location = new Point(12, 77);
            button1.Name = "button1";
            button1.Size = new Size(77, 52);
            button1.TabIndex = 1;
            button1.Text = "%";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button2.Location = new Point(95, 77);
            button2.Name = "button2";
            button2.Size = new Size(77, 52);
            button2.TabIndex = 2;
            button2.Text = "CE";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button3.Location = new Point(178, 77);
            button3.Name = "button3";
            button3.Size = new Size(77, 52);
            button3.TabIndex = 3;
            button3.Text = "C";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button4.Location = new Point(261, 77);
            button4.Name = "button4";
            button4.Size = new Size(77, 52);
            button4.TabIndex = 4;
            button4.Text = "←";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btRemove_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button5.Location = new Point(9, 135);
            button5.Name = "button5";
            button5.Size = new Size(77, 52);
            button5.TabIndex = 1;
            button5.Text = "1/x";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button6.Location = new Point(92, 135);
            button6.Name = "button6";
            button6.Size = new Size(77, 52);
            button6.TabIndex = 2;
            button6.Text = "x²";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button7.Location = new Point(175, 135);
            button7.Name = "button7";
            button7.Size = new Size(77, 52);
            button7.TabIndex = 3;
            button7.Text = "√";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button8.Location = new Point(258, 135);
            button8.Name = "button8";
            button8.Size = new Size(77, 52);
            button8.TabIndex = 4;
            button8.Text = "÷";
            button8.UseVisualStyleBackColor = true;
            button8.Click += btPlus_Click;
            // 
            // button9
            // 
            button9.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button9.Location = new Point(12, 193);
            button9.Name = "button9";
            button9.Size = new Size(77, 52);
            button9.TabIndex = 1;
            button9.Text = "7";
            button9.UseVisualStyleBackColor = true;
            button9.Click += btOne_Click;
            // 
            // button10
            // 
            button10.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button10.Location = new Point(95, 193);
            button10.Name = "button10";
            button10.Size = new Size(77, 52);
            button10.TabIndex = 2;
            button10.Text = "8";
            button10.UseVisualStyleBackColor = true;
            button10.Click += btOne_Click;
            // 
            // button11
            // 
            button11.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button11.Location = new Point(178, 193);
            button11.Name = "button11";
            button11.Size = new Size(77, 52);
            button11.TabIndex = 3;
            button11.Text = "9";
            button11.UseVisualStyleBackColor = true;
            button11.Click += btOne_Click;
            // 
            // button12
            // 
            button12.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button12.Location = new Point(261, 193);
            button12.Name = "button12";
            button12.Size = new Size(77, 52);
            button12.TabIndex = 4;
            button12.Text = "x";
            button12.UseVisualStyleBackColor = true;
            button12.Click += btPlus_Click;
            // 
            // button13
            // 
            button13.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button13.Location = new Point(12, 251);
            button13.Name = "button13";
            button13.Size = new Size(77, 52);
            button13.TabIndex = 1;
            button13.Text = "4";
            button13.UseVisualStyleBackColor = true;
            button13.Click += btOne_Click;
            // 
            // button14
            // 
            button14.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button14.Location = new Point(95, 251);
            button14.Name = "button14";
            button14.Size = new Size(77, 52);
            button14.TabIndex = 2;
            button14.Text = "5";
            button14.UseVisualStyleBackColor = true;
            button14.Click += btOne_Click;
            // 
            // button15
            // 
            button15.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button15.Location = new Point(178, 251);
            button15.Name = "button15";
            button15.Size = new Size(77, 52);
            button15.TabIndex = 3;
            button15.Text = "6";
            button15.UseVisualStyleBackColor = true;
            button15.Click += btOne_Click;
            // 
            // button16
            // 
            button16.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button16.Location = new Point(261, 251);
            button16.Name = "button16";
            button16.Size = new Size(77, 52);
            button16.TabIndex = 4;
            button16.Text = "-";
            button16.UseVisualStyleBackColor = true;
            button16.Click += btPlus_Click;
            // 
            // btOne
            // 
            btOne.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            btOne.Location = new Point(9, 309);
            btOne.Name = "btOne";
            btOne.Size = new Size(77, 52);
            btOne.TabIndex = 1;
            btOne.Text = "1";
            btOne.UseVisualStyleBackColor = true;
            btOne.Click += btOne_Click;
            // 
            // button18
            // 
            button18.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button18.Location = new Point(92, 309);
            button18.Name = "button18";
            button18.Size = new Size(77, 52);
            button18.TabIndex = 2;
            button18.Text = "2";
            button18.UseVisualStyleBackColor = true;
            button18.Click += btOne_Click;
            // 
            // button19
            // 
            button19.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button19.Location = new Point(175, 309);
            button19.Name = "button19";
            button19.Size = new Size(77, 52);
            button19.TabIndex = 3;
            button19.Text = "3";
            button19.UseVisualStyleBackColor = true;
            button19.Click += btOne_Click;
            // 
            // btPlus
            // 
            btPlus.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            btPlus.Location = new Point(258, 309);
            btPlus.Name = "btPlus";
            btPlus.Size = new Size(77, 52);
            btPlus.TabIndex = 4;
            btPlus.Text = "+";
            btPlus.UseVisualStyleBackColor = true;
            btPlus.Click += btPlus_Click;
            // 
            // btRevers
            // 
            btRevers.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            btRevers.Location = new Point(9, 367);
            btRevers.Name = "btRevers";
            btRevers.Size = new Size(77, 52);
            btRevers.TabIndex = 1;
            btRevers.Text = "±";
            btRevers.UseVisualStyleBackColor = true;
            btRevers.Click += btRevers_Click;
            // 
            // button22
            // 
            button22.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button22.Location = new Point(92, 367);
            button22.Name = "button22";
            button22.Size = new Size(77, 52);
            button22.TabIndex = 2;
            button22.Text = "0";
            button22.UseVisualStyleBackColor = true;
            button22.Click += btOne_Click;
            // 
            // btDecimalSeparator
            // 
            btDecimalSeparator.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            btDecimalSeparator.Location = new Point(175, 367);
            btDecimalSeparator.Name = "btDecimalSeparator";
            btDecimalSeparator.Size = new Size(77, 52);
            btDecimalSeparator.TabIndex = 3;
            btDecimalSeparator.Text = ".";
            btDecimalSeparator.UseVisualStyleBackColor = true;
            btDecimalSeparator.Click += btDecimalSeparator_Click;
            // 
            // button24
            // 
            button24.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            button24.Location = new Point(258, 367);
            button24.Name = "button24";
            button24.Size = new Size(77, 52);
            button24.TabIndex = 4;
            button24.Text = "=";
            button24.UseVisualStyleBackColor = true;
            button24.Click += btResult;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.Control;
            ClientSize = new Size(347, 428);
            Controls.Add(button24);
            Controls.Add(btDecimalSeparator);
            Controls.Add(btPlus);
            Controls.Add(button19);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button12);
            Controls.Add(button22);
            Controls.Add(button11);
            Controls.Add(button18);
            Controls.Add(button8);
            Controls.Add(button14);
            Controls.Add(button7);
            Controls.Add(btRevers);
            Controls.Add(button10);
            Controls.Add(btOne);
            Controls.Add(button4);
            Controls.Add(button13);
            Controls.Add(button6);
            Controls.Add(button9);
            Controls.Add(button3);
            Controls.Add(button5);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txDisplay);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            Click += btOne_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txDisplay;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button btOne;
        private Button button18;
        private Button button19;
        private Button btPlus;
        private Button btRevers;
        private Button button22;
        private Button btDecimalSeparator;
        private Button button24;
    }
}
