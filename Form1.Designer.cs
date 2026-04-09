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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            dataGridView1 = new DataGridView();
            button5 = new Button();
            json = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(66, 277);
            button1.Name = "button1";
            button1.Size = new Size(223, 35);
            button1.TabIndex = 0;
            button1.Text = "Dodaj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(330, 277);
            button2.Name = "button2";
            button2.Size = new Size(223, 35);
            button2.TabIndex = 1;
            button2.Text = "Usun";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(66, 318);
            button3.Name = "button3";
            button3.Size = new Size(223, 35);
            button3.TabIndex = 2;
            button3.Text = "Zapis do csv";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(330, 318);
            button4.Name = "button4";
            button4.Size = new Size(223, 35);
            button4.TabIndex = 3;
            button4.Text = "Odczyt z csv";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(66, 31);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(487, 231);
            dataGridView1.TabIndex = 4;
            // 
            // button5
            // 
            button5.Location = new Point(571, 282);
            button5.Name = "button5";
            button5.Size = new Size(56, 30);
            button5.TabIndex = 5;
            button5.Text = "XML";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // json
            // 
            json.Location = new Point(567, 322);
            json.Name = "json";
            json.Size = new Size(63, 29);
            json.TabIndex = 5;
            json.Text = "JSON";
            json.UseVisualStyleBackColor = true;
    
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 386);
            Controls.Add(button5);
            Controls.Add(json);
            Controls.Add(dataGridView1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private DataGridView dataGridView1;
        private Button button5;
        private Button json;
    }
}
