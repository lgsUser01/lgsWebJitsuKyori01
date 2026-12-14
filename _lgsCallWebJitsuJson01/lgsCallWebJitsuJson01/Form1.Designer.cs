namespace lgsCallWebJitsuJson01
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
            button1 = new Button();
            textBoxinputcsvPath = new TextBox();
            textBoxinputcsv = new TextBox();
            button2 = new Button();
            textBoxJSON = new TextBox();
            textBoxpwsh1 = new TextBox();
            button3 = new Button();
            textBoxpwsh2 = new TextBox();
            textBoxURLエンコード = new TextBox();
            label1 = new Label();
            label2 = new Label();
            button4 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(22, 27);
            button1.Name = "button1";
            button1.Size = new Size(183, 29);
            button1.TabIndex = 0;
            button1.Text = "①input.csv読み込み";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBoxinputcsvPath
            // 
            textBoxinputcsvPath.Location = new Point(220, 31);
            textBoxinputcsvPath.Name = "textBoxinputcsvPath";
            textBoxinputcsvPath.Size = new Size(317, 23);
            textBoxinputcsvPath.TabIndex = 1;
            // 
            // textBoxinputcsv
            // 
            textBoxinputcsv.Location = new Point(88, 62);
            textBoxinputcsv.Multiline = true;
            textBoxinputcsv.Name = "textBoxinputcsv";
            textBoxinputcsv.Size = new Size(488, 94);
            textBoxinputcsv.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(22, 162);
            button2.Name = "button2";
            button2.Size = new Size(183, 22);
            button2.TabIndex = 3;
            button2.Text = "②csv→JSON";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBoxJSON
            // 
            textBoxJSON.Location = new Point(88, 190);
            textBoxJSON.Multiline = true;
            textBoxJSON.Name = "textBoxJSON";
            textBoxJSON.ScrollBars = ScrollBars.Vertical;
            textBoxJSON.Size = new Size(488, 104);
            textBoxJSON.TabIndex = 4;
            // 
            // textBoxpwsh1
            // 
            textBoxpwsh1.Location = new Point(593, 62);
            textBoxpwsh1.Multiline = true;
            textBoxpwsh1.Name = "textBoxpwsh1";
            textBoxpwsh1.Size = new Size(286, 111);
            textBoxpwsh1.TabIndex = 5;
            // 
            // button3
            // 
            button3.Location = new Point(22, 309);
            button3.Name = "button3";
            button3.Size = new Size(183, 24);
            button3.TabIndex = 6;
            button3.Text = "③URLエンコード";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBoxpwsh2
            // 
            textBoxpwsh2.Location = new Point(595, 202);
            textBoxpwsh2.Multiline = true;
            textBoxpwsh2.Name = "textBoxpwsh2";
            textBoxpwsh2.ScrollBars = ScrollBars.Vertical;
            textBoxpwsh2.Size = new Size(284, 173);
            textBoxpwsh2.TabIndex = 7;
            // 
            // textBoxURLエンコード
            // 
            textBoxURLエンコード.Location = new Point(89, 345);
            textBoxURLエンコード.Multiline = true;
            textBoxURLエンコード.Name = "textBoxURLエンコード";
            textBoxURLエンコード.Size = new Size(493, 116);
            textBoxURLエンコード.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(588, 36);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 9;
            label1.Text = "②CSV→JSON";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(587, 177);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 10;
            label2.Text = "③URLエンコード";
            // 
            // button4
            // 
            button4.Location = new Point(24, 473);
            button4.Name = "button4";
            button4.Size = new Size(194, 25);
            button4.TabIndex = 11;
            button4.Text = "④HTTP Request";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 840);
            Controls.Add(button4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxURLエンコード);
            Controls.Add(textBoxpwsh2);
            Controls.Add(button3);
            Controls.Add(textBoxpwsh1);
            Controls.Add(textBoxJSON);
            Controls.Add(button2);
            Controls.Add(textBoxinputcsv);
            Controls.Add(textBoxinputcsvPath);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBoxinputcsvPath;
        private TextBox textBoxinputcsv;
        private Button button2;
        private TextBox textBoxJSON;
        private TextBox textBoxpwsh1;
        private Button button3;
        private TextBox textBoxpwsh2;
        private TextBox textBoxURLエンコード;
        private Label label1;
        private Label label2;
        private Button button4;
    }
}
