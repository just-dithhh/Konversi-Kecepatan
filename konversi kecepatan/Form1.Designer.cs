namespace konversi_kecepatan
{
    partial class Form1 : System.Windows.Forms.Form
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
        /// Required method for Designer support - 
        /// do not modify the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtKecepatan = new TextBox();
            txtJariJari = new TextBox();
            rbKm = new RadioButton();
            rbMil = new RadioButton();
            rbKnot = new RadioButton();
            btnHitung = new Button();
            txtHasil = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtKecepatan
            // 
            txtKecepatan.Location = new Point(187, 122);
            txtKecepatan.Margin = new Padding(3, 4, 3, 4);
            txtKecepatan.Name = "txtKecepatan";
            txtKecepatan.Size = new Size(161, 27);
            txtKecepatan.TabIndex = 0;
            // 
            // txtJariJari
            // 
            txtJariJari.Location = new Point(187, 175);
            txtJariJari.Margin = new Padding(3, 4, 3, 4);
            txtJariJari.Name = "txtJariJari";
            txtJariJari.Size = new Size(161, 27);
            txtJariJari.TabIndex = 1;
            // 
            // rbKm
            // 
            rbKm.AutoSize = true;
            rbKm.Location = new Point(541, 121);
            rbKm.Margin = new Padding(3, 4, 3, 4);
            rbKm.Name = "rbKm";
            rbKm.Size = new Size(81, 24);
            rbKm.TabIndex = 2;
            rbKm.Text = "km/jam";
            // 
            // rbMil
            // 
            rbMil.AutoSize = true;
            rbMil.Location = new Point(541, 161);
            rbMil.Margin = new Padding(3, 4, 3, 4);
            rbMil.Name = "rbMil";
            rbMil.Size = new Size(82, 24);
            rbMil.TabIndex = 3;
            rbMil.Text = "mil/jam";
            // 
            // rbKnot
            // 
            rbKnot.AutoSize = true;
            rbKnot.Location = new Point(541, 201);
            rbKnot.Margin = new Padding(3, 4, 3, 4);
            rbKnot.Name = "rbKnot";
            rbKnot.Size = new Size(59, 24);
            rbKnot.TabIndex = 4;
            rbKnot.Text = "knot";
            // 
            // btnHitung
            // 
            btnHitung.Location = new Point(339, 269);
            btnHitung.Margin = new Padding(3, 4, 3, 4);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(86, 31);
            btnHitung.TabIndex = 5;
            btnHitung.Text = "Hitung";
            btnHitung.UseVisualStyleBackColor = true;
            btnHitung.Click += btnHitung_Click;
            // 
            // txtHasil
            // 
            txtHasil.Location = new Point(251, 351);
            txtHasil.Margin = new Padding(3, 4, 3, 4);
            txtHasil.Multiline = true;
            txtHasil.Name = "txtHasil";
            txtHasil.Size = new Size(285, 132);
            txtHasil.TabIndex = 6;
            txtHasil.TextChanged += txtHasil_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 33);
            label1.Name = "label1";
            label1.Size = new Size(212, 31);
            label1.TabIndex = 7;
            label1.Text = "Konversi Kecepatan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(536, 95);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 8;
            label2.Text = "Pilih Satuan";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(84, 121);
            label3.Name = "label3";
            label3.Size = new Size(93, 25);
            label3.TabIndex = 9;
            label3.Text = "Kecepatan";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(84, 175);
            label4.Name = "label4";
            label4.Size = new Size(67, 25);
            label4.TabIndex = 10;
            label4.Text = "Jari Jari";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(187, 347);
            label5.Name = "label5";
            label5.Size = new Size(58, 28);
            label5.TabIndex = 11;
            label5.Text = "Hasil:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(792, 542);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtKecepatan);
            Controls.Add(txtJariJari);
            Controls.Add(rbKm);
            Controls.Add(rbMil);
            Controls.Add(rbKnot);
            Controls.Add(btnHitung);
            Controls.Add(txtHasil);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Konversi Kecepatan";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtKecepatan;
        private System.Windows.Forms.TextBox txtJariJari;
        private System.Windows.Forms.RadioButton rbKm;
        private System.Windows.Forms.RadioButton rbMil;
        private System.Windows.Forms.RadioButton rbKnot;
        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.TextBox txtHasil;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
