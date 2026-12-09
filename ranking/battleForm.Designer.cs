
namespace ranking
{
    partial class battleForm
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
            this.btnSongA = new System.Windows.Forms.Button();
            this.btnSongB = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblVs = new System.Windows.Forms.Label();
            this.lblcancel = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSongA
            // 
            this.btnSongA.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSongA.Location = new System.Drawing.Point(33, 161);
            this.btnSongA.Name = "btnSongA";
            this.btnSongA.Size = new System.Drawing.Size(290, 116);
            this.btnSongA.TabIndex = 0;
            this.btnSongA.Text = "Song A";
            this.btnSongA.UseVisualStyleBackColor = true;
            this.btnSongA.Click += new System.EventHandler(this.btnSongA_Click);
            // 
            // btnSongB
            // 
            this.btnSongB.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSongB.Location = new System.Drawing.Point(503, 161);
            this.btnSongB.Name = "btnSongB";
            this.btnSongB.Size = new System.Drawing.Size(275, 116);
            this.btnSongB.TabIndex = 1;
            this.btnSongB.Text = "Song B";
            this.btnSongB.UseVisualStyleBackColor = true;
            this.btnSongB.Click += new System.EventHandler(this.btnSongB_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(703, 406);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblVs
            // 
            this.lblVs.AutoSize = true;
            this.lblVs.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVs.Location = new System.Drawing.Point(378, 195);
            this.lblVs.Name = "lblVs";
            this.lblVs.Size = new System.Drawing.Size(64, 44);
            this.lblVs.TabIndex = 3;
            this.lblVs.Text = "Vs";
            this.lblVs.Visible = false;
            this.lblVs.Click += new System.EventHandler(this.lblVs_Click);
            // 
            // lblcancel
            // 
            this.lblcancel.AutoSize = true;
            this.lblcancel.Location = new System.Drawing.Point(712, 375);
            this.lblcancel.Name = "lblcancel";
            this.lblcancel.Size = new System.Drawing.Size(49, 17);
            this.lblcancel.TabIndex = 4;
            this.lblcancel.Text = "cancel";
            // 
            // lblProgress
            // 
            this.lblProgress.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgress.Location = new System.Drawing.Point(142, 20);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(172, 44);
            this.lblProgress.TabIndex = 5;
            this.lblProgress.Text = "Progress";
            // 
            // battleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.lblcancel);
            this.Controls.Add(this.lblVs);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSongB);
            this.Controls.Add(this.btnSongA);
            this.Name = "battleForm";
            this.Text = "battleForm";
            this.Load += new System.EventHandler(this.battleForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSongA;
        private System.Windows.Forms.Button btnSongB;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblVs;
        private System.Windows.Forms.Label lblcancel;
        private System.Windows.Forms.Label lblProgress;
    }
}