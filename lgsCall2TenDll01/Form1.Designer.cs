
namespace lgsCallKeiyuTenDll01
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            textBox状況 = new TextBox();
            label5 = new Label();
            textBox時間 = new TextBox();
            textBox距離 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button計算実行 = new Button();
            textBox終点 = new TextBox();
            label終点 = new Label();
            textBox起点 = new TextBox();
            Label起点 = new Label();
            label6 = new Label();
            textBoxSQL接続先 = new TextBox();
            SuspendLayout();
            // 
            // textBox状況
            // 
            textBox状況.Location = new Point(187, 268);
            textBox状況.Margin = new Padding(4, 4, 4, 4);
            textBox状況.Name = "textBox状況";
            textBox状況.Size = new Size(84, 23);
            textBox状況.TabIndex = 29;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(69, 278);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 28;
            label5.Text = "状況";
            // 
            // textBox時間
            // 
            textBox時間.Location = new Point(330, 191);
            textBox時間.Margin = new Padding(4, 4, 4, 4);
            textBox時間.Name = "textBox時間";
            textBox時間.Size = new Size(98, 23);
            textBox時間.TabIndex = 24;
            // 
            // textBox距離
            // 
            textBox距離.Location = new Point(184, 191);
            textBox距離.Margin = new Padding(4, 4, 4, 4);
            textBox距離.Name = "textBox距離";
            textBox距離.Size = new Size(102, 23);
            textBox距離.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 191);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 22;
            label3.Text = "一般道路";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(342, 156);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 21;
            label2.Text = "時間";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(218, 156);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 20;
            label1.Text = "距離";
            // 
            // button計算実行
            // 
            button計算実行.Location = new Point(33, 151);
            button計算実行.Margin = new Padding(4, 4, 4, 4);
            button計算実行.Name = "button計算実行";
            button計算実行.Size = new Size(105, 26);
            button計算実行.TabIndex = 19;
            button計算実行.Text = "計算実行";
            button計算実行.UseVisualStyleBackColor = true;
            button計算実行.Click += button計算実行_Click;
            // 
            // textBox終点
            // 
            textBox終点.Location = new Point(88, 106);
            textBox終点.Margin = new Padding(4, 4, 4, 4);
            textBox終点.Name = "textBox終点";
            textBox終点.Size = new Size(304, 23);
            textBox終点.TabIndex = 18;
            // 
            // label終点
            // 
            label終点.AutoSize = true;
            label終点.Location = new Point(30, 115);
            label終点.Margin = new Padding(4, 0, 4, 0);
            label終点.Name = "label終点";
            label終点.Size = new Size(31, 15);
            label終点.TabIndex = 17;
            label終点.Text = "終点";
            // 
            // textBox起点
            // 
            textBox起点.Location = new Point(88, 66);
            textBox起点.Margin = new Padding(4, 4, 4, 4);
            textBox起点.Name = "textBox起点";
            textBox起点.Size = new Size(308, 23);
            textBox起点.TabIndex = 16;
            // 
            // Label起点
            // 
            Label起点.AutoSize = true;
            Label起点.Location = new Point(30, 75);
            Label起点.Margin = new Padding(4, 0, 4, 0);
            Label起点.Name = "Label起点";
            Label起点.Size = new Size(31, 15);
            Label起点.TabIndex = 15;
            Label起点.Text = "起点";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 28);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 30;
            label6.Text = "SQL接続先";
            // 
            // textBoxSQL接続先
            // 
            textBoxSQL接続先.Location = new Point(88, 19);
            textBoxSQL接続先.Margin = new Padding(4, 4, 4, 4);
            textBoxSQL接続先.Name = "textBoxSQL接続先";
            textBoxSQL接続先.Size = new Size(303, 23);
            textBoxSQL接続先.TabIndex = 31;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 319);
            Controls.Add(textBoxSQL接続先);
            Controls.Add(label6);
            Controls.Add(textBox状況);
            Controls.Add(label5);
            Controls.Add(textBox時間);
            Controls.Add(textBox距離);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button計算実行);
            Controls.Add(textBox終点);
            Controls.Add(label終点);
            Controls.Add(textBox起点);
            Controls.Add(Label起点);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox状況;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox時間;
        private System.Windows.Forms.TextBox textBox距離;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button計算実行;
        private System.Windows.Forms.TextBox textBox終点;
        private System.Windows.Forms.Label label終点;
        private System.Windows.Forms.TextBox textBox起点;
        private System.Windows.Forms.Label Label起点;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxSQL接続先;
    }
}

