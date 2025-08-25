namespace DataBaseAPP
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
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            dataview = new DataGridView();
            panel2 = new Panel();
            panel3 = new Panel();
            MANAGEPAN = new Panel();
            label5 = new Label();
            button3 = new Button();
            manageCB = new ComboBox();
            button2 = new Button();
            button1 = new Button();
            label4 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataview).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(dataview);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(6, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1254, 660);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(461, 310);
            label2.Name = "label2";
            label2.Size = new Size(111, 37);
            label2.TabIndex = 5;
            label2.Text = "BIRDS";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(461, 6);
            label1.Name = "label1";
            label1.Size = new Size(125, 37);
            label1.TabIndex = 4;
            label1.Text = "BOOKS";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(461, 361);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(768, 287);
            dataGridView1.TabIndex = 3;
            // 
            // dataview
            // 
            dataview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataview.Location = new Point(461, 52);
            dataview.Name = "dataview";
            dataview.RowHeadersWidth = 51;
            dataview.Size = new Size(768, 240);
            dataview.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.AccessibleName = "DATA CONTROLER";
            panel2.BackColor = SystemColors.GradientActiveCaption;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(4, 6);
            panel2.Name = "panel2";
            panel2.Size = new Size(438, 647);
            panel2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Yellow;
            panel3.Controls.Add(MANAGEPAN);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(manageCB);
            panel3.Location = new Point(3, 173);
            panel3.Name = "panel3";
            panel3.Size = new Size(428, 467);
            panel3.TabIndex = 10;
            // 
            // MANAGEPAN
            // 
            MANAGEPAN.BackColor = Color.LightGreen;
            MANAGEPAN.BorderStyle = BorderStyle.Fixed3D;
            MANAGEPAN.Location = new Point(9, 86);
            MANAGEPAN.Name = "MANAGEPAN";
            MANAGEPAN.Size = new Size(410, 368);
            MANAGEPAN.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BorderStyle = BorderStyle.Fixed3D;
            label5.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(31, 13);
            label5.Name = "label5";
            label5.Size = new Size(363, 37);
            label5.TabIndex = 7;
            label5.Text = "WELCOME TO GALARY";
            label5.Click += label5_Click;
            // 
            // button3
            // 
            button3.Location = new Point(300, 53);
            button3.Name = "button3";
            button3.Size = new Size(119, 29);
            button3.TabIndex = 1;
            button3.Text = "OK";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // manageCB
            // 
            manageCB.FormattingEnabled = true;
            manageCB.Items.AddRange(new object[] { "Add Birds", "Add Books", "", "Manage Data" });
            manageCB.Location = new Point(10, 53);
            manageCB.Name = "manageCB";
            manageCB.Size = new Size(284, 28);
            manageCB.TabIndex = 0;
            // 
            // button2
            // 
            button2.Location = new Point(211, 125);
            button2.Name = "button2";
            button2.Size = new Size(211, 29);
            button2.TabIndex = 9;
            button2.Text = "SIGNUP";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(13, 125);
            button1.Name = "button1";
            button1.Size = new Size(192, 29);
            button1.TabIndex = 8;
            button1.Text = "LOGIN";
            button1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.Fixed3D;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(13, 78);
            label4.Name = "label4";
            label4.Size = new Size(123, 25);
            label4.TabIndex = 6;
            label4.Text = "USERNAME";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(142, 76);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(280, 27);
            textBox1.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(34, 15);
            label3.Name = "label3";
            label3.Size = new Size(363, 37);
            label3.TabIndex = 6;
            label3.Text = "WELCOME TO GALARY";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 668);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataview).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private DataGridView dataview;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private Label label4;
        private Panel panel3;
        private Button button2;
        private Button button1;
        private ComboBox manageCB;
        private Button button3;
        private Label label5;
        private Panel MANAGEPAN;
    }
}
