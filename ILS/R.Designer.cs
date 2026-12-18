namespace ILS
{
    partial class R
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
            this.label4 = new System.Windows.Forms.Label();
            this.m_zr = new System.Windows.Forms.TextBox();
            this.m_nmr = new System.Windows.Forms.TextBox();
            this.m_npr = new System.Windows.Forms.TextBox();
            this.m_nextr = new System.Windows.Forms.TextBox();
            this.IDC_NEXTR_BUTTON = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Резистор R";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 69);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Узел n+";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 100);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Узел n-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 131);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(164, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Сопротивление (КОм)";
            // 
            // m_zr
            // 
            this.m_zr.Location = new System.Drawing.Point(222, 129);
            this.m_zr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.m_zr.Name = "m_zr";
            this.m_zr.Size = new System.Drawing.Size(63, 27);
            this.m_zr.TabIndex = 1;
            this.m_zr.Text = "0";
            // 
            // m_nmr
            // 
            this.m_nmr.Location = new System.Drawing.Point(222, 98);
            this.m_nmr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.m_nmr.Name = "m_nmr";
            this.m_nmr.Size = new System.Drawing.Size(63, 27);
            this.m_nmr.TabIndex = 1;
            this.m_nmr.Text = "0";
            // 
            // m_npr
            // 
            this.m_npr.Location = new System.Drawing.Point(222, 67);
            this.m_npr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.m_npr.Name = "m_npr";
            this.m_npr.Size = new System.Drawing.Size(63, 27);
            this.m_npr.TabIndex = 1;
            this.m_npr.Text = "0";
            // 
            // m_nextr
            // 
            this.m_nextr.Location = new System.Drawing.Point(222, 36);
            this.m_nextr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.m_nextr.Name = "m_nextr";
            this.m_nextr.ReadOnly = true;
            this.m_nextr.Size = new System.Drawing.Size(63, 27);
            this.m_nextr.TabIndex = 1;
            this.m_nextr.Text = "1";
            this.m_nextr.TextChanged += new System.EventHandler(this.m_nextr_TextChanged);
            // 
            // IDC_NEXTR_BUTTON
            // 
            this.IDC_NEXTR_BUTTON.Location = new System.Drawing.Point(114, 191);
            this.IDC_NEXTR_BUTTON.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.IDC_NEXTR_BUTTON.Name = "IDC_NEXTR_BUTTON";
            this.IDC_NEXTR_BUTTON.Size = new System.Drawing.Size(105, 29);
            this.IDC_NEXTR_BUTTON.TabIndex = 2;
            this.IDC_NEXTR_BUTTON.Text = "Следующий";
            this.IDC_NEXTR_BUTTON.UseVisualStyleBackColor = true;
            this.IDC_NEXTR_BUTTON.Click += new System.EventHandler(this.IDC_NEXTR_BUTTON_Click);
            // 
            // R
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(335, 268);
            this.Controls.Add(this.IDC_NEXTR_BUTTON);
            this.Controls.Add(this.m_nextr);
            this.Controls.Add(this.m_npr);
            this.Controls.Add(this.m_nmr);
            this.Controls.Add(this.m_zr);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "R";
            this.Text = "R";
            this.Load += new System.EventHandler(this.R_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox m_zr;
        private System.Windows.Forms.TextBox m_nmr;
        private System.Windows.Forms.TextBox m_npr;
        private System.Windows.Forms.TextBox m_nextr;
        private System.Windows.Forms.Button IDC_NEXTR_BUTTON;
    }
}