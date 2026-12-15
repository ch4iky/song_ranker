
namespace ranking
{
    partial class battlesFrom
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
            this.lblProgress = new System.Windows.Forms.Label();
            this.btnSongA = new System.Windows.Forms.Button();
            this.btnSongB = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.Progbar_status = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgress.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblProgress.Location = new System.Drawing.Point(395, 222);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(65, 28);
            this.lblProgress.TabIndex = 0;
            this.lblProgress.Text = "label1";
            this.lblProgress.Click += new System.EventHandler(this.lblProgress_Click);
            // 
            // btnSongA
            // 
            this.btnSongA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSongA.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.btnSongA.Location = new System.Drawing.Point(51, 111);
            this.btnSongA.Name = "btnSongA";
            this.btnSongA.Size = new System.Drawing.Size(250, 250);
            this.btnSongA.TabIndex = 1;
            this.btnSongA.Text = "button1";
            this.btnSongA.UseVisualStyleBackColor = true;
            this.btnSongA.Click += new System.EventHandler(this.btnSongA_Click);
            // 
            // btnSongB
            // 
            this.btnSongB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSongB.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.btnSongB.Location = new System.Drawing.Point(568, 111);
            this.btnSongB.Name = "btnSongB";
            this.btnSongB.Size = new System.Drawing.Size(250, 250);
            this.btnSongB.TabIndex = 2;
            this.btnSongB.Text = "button2";
            this.btnSongB.UseVisualStyleBackColor = true;
            this.btnSongB.Click += new System.EventHandler(this.btnSongB_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.btnCancel.Location = new System.Drawing.Point(723, 433);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 41);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "button3";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // Progbar_status
            // 
            this.Progbar_status.Location = new System.Drawing.Point(51, 12);
            this.Progbar_status.Name = "Progbar_status";
            this.Progbar_status.Size = new System.Drawing.Size(767, 25);
            this.Progbar_status.TabIndex = 4;
            // 
            // battlesFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(852, 486);
            this.Controls.Add(this.Progbar_status);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSongB);
            this.Controls.Add(this.btnSongA);
            this.Controls.Add(this.lblProgress);
            this.Name = "battlesFrom";
            this.Text = "battlesFrom";
            this.Load += new System.EventHandler(this.battlesFrom_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Button btnSongA;
        private System.Windows.Forms.Button btnSongB;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ProgressBar Progbar_status;
    }
}