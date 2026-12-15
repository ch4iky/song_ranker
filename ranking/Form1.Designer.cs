
namespace ranking
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.btnImportList = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRank = new System.Windows.Forms.Button();
            this.lstRanking = new System.Windows.Forms.ListBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.picboxstar2 = new System.Windows.Forms.PictureBox();
            this.picboxstar1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picboxstar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picboxstar1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnImportList
            // 
            this.btnImportList.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImportList.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.btnImportList.Location = new System.Drawing.Point(53, 12);
            this.btnImportList.Name = "btnImportList";
            this.btnImportList.Size = new System.Drawing.Size(241, 75);
            this.btnImportList.TabIndex = 4;
            this.btnImportList.Text = "Import";
            this.btnImportList.UseVisualStyleBackColor = true;
            this.btnImportList.Click += new System.EventHandler(this.btnImportList_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblStatus.Location = new System.Drawing.Point(343, 36);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(79, 32);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status";
            // 
            // btnRank
            // 
            this.btnRank.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRank.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.btnRank.Location = new System.Drawing.Point(605, 12);
            this.btnRank.Name = "btnRank";
            this.btnRank.Size = new System.Drawing.Size(185, 75);
            this.btnRank.TabIndex = 6;
            this.btnRank.Text = "Rank";
            this.btnRank.UseVisualStyleBackColor = true;
            this.btnRank.Click += new System.EventHandler(this.btnRank_Click);
            // 
            // lstRanking
            // 
            this.lstRanking.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstRanking.BackColor = System.Drawing.Color.Lavender;
            this.lstRanking.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRanking.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.lstRanking.FormattingEnabled = true;
            this.lstRanking.ItemHeight = 28;
            this.lstRanking.Location = new System.Drawing.Point(221, 128);
            this.lstRanking.Name = "lstRanking";
            this.lstRanking.Size = new System.Drawing.Size(409, 228);
            this.lstRanking.TabIndex = 7;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 16;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // picboxstar2
            // 
            this.picboxstar2.Location = new System.Drawing.Point(684, 118);
            this.picboxstar2.Name = "picboxstar2";
            this.picboxstar2.Size = new System.Drawing.Size(250, 250);
            this.picboxstar2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picboxstar2.TabIndex = 9;
            this.picboxstar2.TabStop = false;
            // 
            // picboxstar1
            // 
            this.picboxstar1.BackColor = System.Drawing.Color.Azure;
            this.picboxstar1.Location = new System.Drawing.Point(12, 277);
            this.picboxstar1.Name = "picboxstar1";
            this.picboxstar1.Size = new System.Drawing.Size(200, 200);
            this.picboxstar1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picboxstar1.TabIndex = 8;
            this.picboxstar1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(896, 489);
            this.Controls.Add(this.picboxstar2);
            this.Controls.Add(this.picboxstar1);
            this.Controls.Add(this.lstRanking);
            this.Controls.Add(this.btnRank);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnImportList);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picboxstar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picboxstar1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnImportList;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRank;
        private System.Windows.Forms.ListBox lstRanking;
        private System.Windows.Forms.PictureBox picboxstar1;
        private System.Windows.Forms.PictureBox picboxstar2;
        private System.Windows.Forms.Timer timer1;
    }
}

