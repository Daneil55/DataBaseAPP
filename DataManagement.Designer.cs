namespace DataBaseAPP
{
    partial class DataManagement
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label3 = new Label();
            comboBox1 = new ComboBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            panel1 = new Panel();
            label1 = new Label();
            textBox1 = new TextBox();
            panel2 = new Panel();
            label4 = new Label();
            button3 = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(32, 10);
            label3.Name = "label3";
            label3.Size = new Size(336, 37);
            label3.TabIndex = 8;
            label3.Text = "MANAGE YOUR DATA";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Seach Books", "Search Birds", "Delete Books", "Delete Birds" });
            comboBox1.Location = new Point(21, 50);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(360, 28);
            comboBox1.TabIndex = 9;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Pink;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(21, 84);
            panel1.Name = "panel1";
            panel1.Size = new Size(360, 113);
            panel1.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 11);
            label1.Name = "label1";
            label1.Size = new Size(309, 27);
            label1.TabIndex = 14;
            label1.Text = "SEARCH FOR YOUR HERE";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(11, 59);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(336, 27);
            textBox1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.AntiqueWhite;
            panel2.Controls.Add(label4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(21, 203);
            panel2.Name = "panel2";
            panel2.Size = new Size(360, 113);
            panel2.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.Fixed3D;
            label4.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(11, 45);
            label4.Name = "label4";
            label4.Size = new Size(292, 22);
            label4.TabIndex = 18;
            label4.Text = "ENTER YOUR HERE ID TO DELETE";
            // 
            // button3
            // 
            button3.Location = new Point(269, 69);
            button3.Name = "button3";
            button3.Size = new Size(78, 29);
            button3.TabIndex = 17;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(10, 70);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(253, 27);
            textBox2.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(48, 9);
            label2.Name = "label2";
            label2.Size = new Size(255, 27);
            label2.TabIndex = 15;
            label2.Text = "DELETE  YOUR HERE";
            // 
            // button1
            // 
            button1.Location = new Point(21, 322);
            button1.Name = "button1";
            button1.Size = new Size(166, 29);
            button1.TabIndex = 12;
            button1.Text = "DISPLAY BOOKS";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(209, 322);
            button2.Name = "button2";
            button2.Size = new Size(172, 29);
            button2.TabIndex = 13;
            button2.Text = "DISPLAY BIRDS";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // DataManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Violet;
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Name = "DataManagement";
            Size = new Size(437, 381);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private ComboBox comboBox1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel panel1;
        private Label label1;
        private TextBox textBox1;
        private Panel panel2;
        private Button button1;
        private Button button2;
        private Label label4;
        private Button button3;
        private TextBox textBox2;
        private Label label2;
    }
}
