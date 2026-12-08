namespace Demo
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
            btnHo = new Button();
            btnTen = new Button();
            btnHoTen = new Button();
            label1 = new Label();
            label2 = new Label();
            txtHo = new TextBox();
            txtTen = new TextBox();
            btnKetThuc = new Button();
            lblHoTen = new Label();
            SuspendLayout();
            // 
            // btnHo
            // 
            btnHo.Location = new Point(113, 192);
            btnHo.Name = "btnHo";
            btnHo.Size = new Size(112, 34);
            btnHo.TabIndex = 0;
            btnHo.Text = "Họ Lót";
            btnHo.UseVisualStyleBackColor = true;
            btnHo.Click += btnHo_Click;
            // 
            // btnTen
            // 
            btnTen.Location = new Point(342, 192);
            btnTen.Name = "btnTen";
            btnTen.Size = new Size(112, 34);
            btnTen.TabIndex = 1;
            btnTen.Text = "Tên";
            btnTen.UseVisualStyleBackColor = true;
            btnTen.Click += btnTen_Click;
            // 
            // btnHoTen
            // 
            btnHoTen.Location = new Point(557, 192);
            btnHoTen.Name = "btnHoTen";
            btnHoTen.Size = new Size(112, 34);
            btnHoTen.TabIndex = 2;
            btnHoTen.Text = "Họ và Tên";
            btnHoTen.UseVisualStyleBackColor = true;
            btnHoTen.Click += btnHoTen_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 88);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 3;
            label1.Text = "Họ lót:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 136);
            label2.Name = "label2";
            label2.Size = new Size(42, 25);
            label2.TabIndex = 4;
            label2.Text = "Tên:";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(130, 88);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(565, 31);
            txtHo.TabIndex = 5;
            // 
            // txtTen
            // 
            txtTen.BackColor = Color.LightPink;
            txtTen.Location = new Point(130, 133);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(565, 31);
            txtTen.TabIndex = 6;
            // 
            // btnKetThuc
            // 
            btnKetThuc.Location = new Point(277, 252);
            btnKetThuc.Name = "btnKetThuc";
            btnKetThuc.Size = new Size(243, 34);
            btnKetThuc.TabIndex = 7;
            btnKetThuc.Text = "Thoát Chương Trình";
            btnKetThuc.UseVisualStyleBackColor = true;
            btnKetThuc.Click += btnKetThuc_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.BackColor = SystemColors.MenuHighlight;
            lblHoTen.Location = new Point(-2, -2);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(753, 70);
            lblHoTen.TabIndex = 8;
            lblHoTen.DoubleClick += lblHoTen_DoubleClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 300);
            Controls.Add(lblHoTen);
            Controls.Add(btnKetThuc);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHoTen);
            Controls.Add(btnTen);
            Controls.Add(btnHo);
            Name = "Form1";
            Text = "Bài Tập Họ Tên";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHo;
        private Button btnTen;
        private Button btnHoTen;
        private Label label1;
        private Label label2;
        private TextBox txtHo;
        private TextBox txtTen;
        private Button btnKetThuc;
        private Label lblHoTen;
    }
}
