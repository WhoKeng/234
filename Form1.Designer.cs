namespace Test
{
    partial class mainForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Exitbtn = new System.Windows.Forms.Button();
            this.TraPhiLabel = new System.Windows.Forms.Label();
            this.KhongTraPhiLabel = new System.Windows.Forms.Label();
            this.TienThuDuocLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(81, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số xe trả phí";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(81, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(309, 39);
            this.label2.TabIndex = 1;
            this.label2.Text = "Số xe không trả phí";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(81, 296);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(262, 39);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số tiền thu được";
            // 
            // Exitbtn
            // 
            this.Exitbtn.Location = new System.Drawing.Point(328, 362);
            this.Exitbtn.Name = "Exitbtn";
            this.Exitbtn.Size = new System.Drawing.Size(98, 62);
            this.Exitbtn.TabIndex = 6;
            this.Exitbtn.Text = "Th&oát";
            this.Exitbtn.UseVisualStyleBackColor = true;
            this.Exitbtn.Click += new System.EventHandler(this.Exitbtn_Click);
            // 
            // TraPhiLabel
            // 
            this.TraPhiLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.TraPhiLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TraPhiLabel.ForeColor = System.Drawing.Color.Red;
            this.TraPhiLabel.Location = new System.Drawing.Point(456, 101);
            this.TraPhiLabel.Name = "TraPhiLabel";
            this.TraPhiLabel.Size = new System.Drawing.Size(106, 31);
            this.TraPhiLabel.TabIndex = 7;
            this.TraPhiLabel.Text = "0";
            // 
            // KhongTraPhiLabel
            // 
            this.KhongTraPhiLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.KhongTraPhiLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KhongTraPhiLabel.ForeColor = System.Drawing.Color.Red;
            this.KhongTraPhiLabel.Location = new System.Drawing.Point(456, 198);
            this.KhongTraPhiLabel.Name = "KhongTraPhiLabel";
            this.KhongTraPhiLabel.Size = new System.Drawing.Size(106, 31);
            this.KhongTraPhiLabel.TabIndex = 8;
            this.KhongTraPhiLabel.Text = "0";
            // 
            // TienThuDuocLabel
            // 
            this.TienThuDuocLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.TienThuDuocLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TienThuDuocLabel.ForeColor = System.Drawing.Color.Red;
            this.TienThuDuocLabel.Location = new System.Drawing.Point(456, 296);
            this.TienThuDuocLabel.Name = "TienThuDuocLabel";
            this.TienThuDuocLabel.Size = new System.Drawing.Size(106, 31);
            this.TienThuDuocLabel.TabIndex = 9;
            this.TienThuDuocLabel.Text = "0";
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TienThuDuocLabel);
            this.Controls.Add(this.KhongTraPhiLabel);
            this.Controls.Add(this.TraPhiLabel);
            this.Controls.Add(this.Exitbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Name = "mainForm";
            this.Text = "Trạm Thu Phí";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.mainForm_FormClosing);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mainForm_KeyPress);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Exitbtn;
        private System.Windows.Forms.Label TraPhiLabel;
        private System.Windows.Forms.Label KhongTraPhiLabel;
        private System.Windows.Forms.Label TienThuDuocLabel;
    }
}

