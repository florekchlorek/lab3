namespace WinFormsApp1
{
    partial class Form4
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            cmbStanowisko = new ComboBox();
            txtImie = new TextBox();
            Wiek = new TextBox();
            txtNazwisko = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(429, 144);
            button1.Name = "button1";
            button1.Size = new Size(166, 36);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(429, 219);
            button2.Name = "button2";
            button2.Size = new Size(166, 36);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // cmbStanowisko
            // 
            cmbStanowisko.FormattingEnabled = true;
            cmbStanowisko.Location = new Point(65, 227);
            cmbStanowisko.Name = "cmbStanowisko";
            cmbStanowisko.Size = new Size(175, 28);
            cmbStanowisko.TabIndex = 2;
            // 
            // txtImie
            // 
            txtImie.Location = new Point(65, 85);
            txtImie.Name = "txtImie";
            txtImie.Size = new Size(175, 27);
            txtImie.TabIndex = 3;
            // 
            // Wiek
            // 
            Wiek.Location = new Point(65, 177);
            Wiek.Name = "Wiek";
            Wiek.Size = new Size(175, 27);
            Wiek.TabIndex = 4;
            // 
            // txtNazwisko
            // 
            txtNazwisko.Location = new Point(65, 131);
            txtNazwisko.Name = "txtNazwisko";
            txtNazwisko.Size = new Size(175, 27);
            txtNazwisko.TabIndex = 5;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtNazwisko);
            Controls.Add(Wiek);
            Controls.Add(txtImie);
            Controls.Add(cmbStanowisko);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private ComboBox cmbStanowisko;
        private TextBox txtImie;
        private TextBox Wiek;
        private TextBox txtNazwisko;
    }
}