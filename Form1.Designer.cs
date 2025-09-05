namespace pethotelrevisi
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
            lblpethotel = new Label();
            lblformat = new Label();
            lblanimal = new Label();
            lblcustomers = new Label();
            txtcustomer = new TextBox();
            txtanimal = new TextBox();
            gbformat = new GroupBox();
            lbldurasi = new Label();
            lbldays = new Label();
            groupBox1 = new GroupBox();
            cbdays = new ComboBox();
            lbltanggal = new Label();
            dtptanggal = new DateTimePicker();
            lbltotal = new Label();
            lblbayar = new Label();
            lblkembali = new Label();
            txttotal = new TextBox();
            txtbayar = new TextBox();
            txtkembali = new TextBox();
            gbformat.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblpethotel
            // 
            lblpethotel.AutoSize = true;
            lblpethotel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpethotel.Location = new Point(340, 37);
            lblpethotel.Name = "lblpethotel";
            lblpethotel.Size = new Size(139, 38);
            lblpethotel.TabIndex = 0;
            lblpethotel.Text = "Pet Hotel";
            // 
            // lblformat
            // 
            lblformat.AutoSize = true;
            lblformat.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblformat.Location = new Point(12, 4);
            lblformat.Name = "lblformat";
            lblformat.Size = new Size(75, 28);
            lblformat.TabIndex = 1;
            lblformat.Text = "Format";
            // 
            // lblanimal
            // 
            lblanimal.AutoSize = true;
            lblanimal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblanimal.Location = new Point(12, 94);
            lblanimal.Name = "lblanimal";
            lblanimal.Size = new Size(67, 25);
            lblanimal.TabIndex = 2;
            lblanimal.Text = "Animal";
            // 
            // lblcustomers
            // 
            lblcustomers.AutoSize = true;
            lblcustomers.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcustomers.Location = new Point(12, 53);
            lblcustomers.Name = "lblcustomers";
            lblcustomers.Size = new Size(89, 25);
            lblcustomers.TabIndex = 3;
            lblcustomers.Text = "Customer";
            // 
            // txtcustomer
            // 
            txtcustomer.Location = new Point(133, 50);
            txtcustomer.Name = "txtcustomer";
            txtcustomer.Size = new Size(155, 31);
            txtcustomer.TabIndex = 4;
            // 
            // txtanimal
            // 
            txtanimal.Location = new Point(133, 91);
            txtanimal.Name = "txtanimal";
            txtanimal.Size = new Size(155, 31);
            txtanimal.TabIndex = 5;
            // 
            // gbformat
            // 
            gbformat.Controls.Add(txtanimal);
            gbformat.Controls.Add(txtcustomer);
            gbformat.Controls.Add(lblcustomers);
            gbformat.Controls.Add(lblanimal);
            gbformat.Controls.Add(lblformat);
            gbformat.Location = new Point(85, 110);
            gbformat.Name = "gbformat";
            gbformat.Size = new Size(313, 146);
            gbformat.TabIndex = 6;
            gbformat.TabStop = false;
            // 
            // lbldurasi
            // 
            lbldurasi.AutoSize = true;
            lbldurasi.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbldurasi.Location = new Point(9, 1);
            lbldurasi.Name = "lbldurasi";
            lbldurasi.Size = new Size(67, 28);
            lbldurasi.TabIndex = 6;
            lbldurasi.Text = "Durasi";
            // 
            // lbldays
            // 
            lbldays.AutoSize = true;
            lbldays.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbldays.Location = new Point(9, 46);
            lbldays.Name = "lbldays";
            lbldays.Size = new Size(51, 25);
            lbldays.TabIndex = 6;
            lbldays.Text = "Days";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbdays);
            groupBox1.Controls.Add(lbldays);
            groupBox1.Controls.Add(lbldurasi);
            groupBox1.Location = new Point(88, 296);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(315, 96);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            // 
            // cbdays
            // 
            cbdays.FormattingEnabled = true;
            cbdays.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7" });
            cbdays.Location = new Point(130, 43);
            cbdays.Name = "cbdays";
            cbdays.Size = new Size(155, 33);
            cbdays.TabIndex = 8;
            // 
            // lbltanggal
            // 
            lbltanggal.AutoSize = true;
            lbltanggal.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbltanggal.Location = new Point(572, 114);
            lbltanggal.Name = "lbltanggal";
            lbltanggal.Size = new Size(80, 28);
            lbltanggal.TabIndex = 6;
            lbltanggal.Text = "Tanggal";
            // 
            // dtptanggal
            // 
            dtptanggal.Location = new Point(498, 160);
            dtptanggal.Name = "dtptanggal";
            dtptanggal.Size = new Size(250, 31);
            dtptanggal.TabIndex = 8;
            // 
            // lbltotal
            // 
            lbltotal.AutoSize = true;
            lbltotal.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbltotal.Location = new Point(498, 244);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(66, 28);
            lbltotal.TabIndex = 9;
            lbltotal.Text = "TOTAL";
            // 
            // lblbayar
            // 
            lblbayar.AutoSize = true;
            lblbayar.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblbayar.Location = new Point(498, 301);
            lblbayar.Name = "lblbayar";
            lblbayar.Size = new Size(69, 28);
            lblbayar.TabIndex = 10;
            lblbayar.Text = "BAYAR";
            // 
            // lblkembali
            // 
            lblkembali.AutoSize = true;
            lblkembali.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblkembali.Location = new Point(498, 364);
            lblkembali.Name = "lblkembali";
            lblkembali.Size = new Size(90, 28);
            lblkembali.TabIndex = 11;
            lblkembali.Text = "KEMBALI";
            // 
            // txttotal
            // 
            txttotal.Location = new Point(593, 244);
            txttotal.Name = "txttotal";
            txttotal.Size = new Size(155, 31);
            txttotal.TabIndex = 6;
            // 
            // txtbayar
            // 
            txtbayar.Location = new Point(593, 301);
            txtbayar.Name = "txtbayar";
            txtbayar.Size = new Size(155, 31);
            txtbayar.TabIndex = 12;
            // 
            // txtkembali
            // 
            txtkembali.Location = new Point(593, 364);
            txtkembali.Name = "txtkembali";
            txtkembali.Size = new Size(155, 31);
            txtkembali.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtkembali);
            Controls.Add(txtbayar);
            Controls.Add(txttotal);
            Controls.Add(lblkembali);
            Controls.Add(lblbayar);
            Controls.Add(lbltotal);
            Controls.Add(dtptanggal);
            Controls.Add(lbltanggal);
            Controls.Add(groupBox1);
            Controls.Add(gbformat);
            Controls.Add(lblpethotel);
            Name = "Form1";
            Text = "Form1";
            gbformat.ResumeLayout(false);
            gbformat.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblpethotel;
        private Label lblformat;
        private Label lblanimal;
        private Label lblcustomers;
        private TextBox txtcustomer;
        private TextBox txtanimal;
        private GroupBox gbformat;
        private Label lbldurasi;
        private Label lbldays;
        private GroupBox groupBox1;
        private ComboBox cbdays;
        private Label lbltanggal;
        private DateTimePicker dtptanggal;
        private Label lbltotal;
        private Label lblbayar;
        private Label lblkembali;
        private TextBox txttotal;
        private TextBox txtbayar;
        private TextBox txtkembali;
    }
}
