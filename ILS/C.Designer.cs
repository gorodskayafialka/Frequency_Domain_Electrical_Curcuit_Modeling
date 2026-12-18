namespace ILS
{
    partial class C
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
            this.m_nextc = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.m_npc = new System.Windows.Forms.TextBox();
            this.m_nmc = new System.Windows.Forms.TextBox();
            this.m_zc = new System.Windows.Forms.TextBox();
            this.IDC_NEXTC_BUTTON = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // m_nextc
            // 
            this.m_nextc.Location = new System.Drawing.Point(360, 57);
            this.m_nextc.Name = "m_nextc";
            this.m_nextc.ReadOnly = true;
            this.m_nextc.Size = new System.Drawing.Size(100, 39);
            this.m_nextc.TabIndex = 0;
            this.m_nextc.Text = "1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(60, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Конденсатор C";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(60, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Узел n+";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(60, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 32);
            this.label3.TabIndex = 1;
            this.label3.Text = "Узел n-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(60, 210);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 32);
            this.label4.TabIndex = 1;
            this.label4.Text = "Ёмкость (мкФ)";
            // 
            // m_npc
            // 
            this.m_npc.Location = new System.Drawing.Point(360, 107);
            this.m_npc.Name = "m_npc";
            this.m_npc.Size = new System.Drawing.Size(100, 39);
            this.m_npc.TabIndex = 0;
            this.m_npc.Text = "0";
            // 
            // m_nmc
            // 
            this.m_nmc.Location = new System.Drawing.Point(360, 157);
            this.m_nmc.Name = "m_nmc";
            this.m_nmc.Size = new System.Drawing.Size(100, 39);
            this.m_nmc.TabIndex = 0;
            this.m_nmc.Text = "0";
            // 
            // m_zc
            // 
            this.m_zc.Location = new System.Drawing.Point(360, 207);
            this.m_zc.Name = "m_zc";
            this.m_zc.Size = new System.Drawing.Size(100, 39);
            this.m_zc.TabIndex = 0;
            this.m_zc.Text = "0";
            // 
            // IDC_NEXTC_BUTTON
            // 
            this.IDC_NEXTC_BUTTON.Location = new System.Drawing.Point(185, 305);
            this.IDC_NEXTC_BUTTON.Name = "IDC_NEXTC_BUTTON";
            this.IDC_NEXTC_BUTTON.Size = new System.Drawing.Size(171, 46);
            this.IDC_NEXTC_BUTTON.TabIndex = 2;
            this.IDC_NEXTC_BUTTON.Text = "Следующий";
            this.IDC_NEXTC_BUTTON.UseVisualStyleBackColor = true;
            this.IDC_NEXTC_BUTTON.Click += new System.EventHandler(this.IDC_NEXTC_BUTTON_Click);
            // 
            // C
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 429);
            this.Controls.Add(this.IDC_NEXTC_BUTTON);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.m_zc);
            this.Controls.Add(this.m_nmc);
            this.Controls.Add(this.m_npc);
            this.Controls.Add(this.m_nextc);
            this.Name = "C";
            this.Text = "C";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox m_nextc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox m_npc;
        private System.Windows.Forms.TextBox m_nmc;
        private System.Windows.Forms.TextBox m_zc;
        private System.Windows.Forms.Button IDC_NEXTC_BUTTON;
    }
}