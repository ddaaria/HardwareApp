namespace HardwareApp
{
    partial class ProcesorControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNume = new System.Windows.Forms.Label();
            this.lblProducator = new System.Windows.Forms.Label();
            this.lblPret = new System.Windows.Forms.Label();
            this.lblSocket = new System.Windows.Forms.Label();
            this.lblNuclee = new System.Windows.Forms.Label();
            this.lblFrecventa = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(129, 26);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(38, 13);
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Nume:";
            // 
            // lblProducator
            // 
            this.lblProducator.AutoSize = true;
            this.lblProducator.Location = new System.Drawing.Point(129, 64);
            this.lblProducator.Name = "lblProducator";
            this.lblProducator.Size = new System.Drawing.Size(62, 13);
            this.lblProducator.TabIndex = 1;
            this.lblProducator.Text = "Producator:";
            // 
            // lblPret
            // 
            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(129, 98);
            this.lblPret.Name = "lblPret";
            this.lblPret.Size = new System.Drawing.Size(29, 13);
            this.lblPret.TabIndex = 2;
            this.lblPret.Text = "Pret:";
            // 
            // lblSocket
            // 
            this.lblSocket.AutoSize = true;
            this.lblSocket.Location = new System.Drawing.Point(129, 134);
            this.lblSocket.Name = "lblSocket";
            this.lblSocket.Size = new System.Drawing.Size(44, 13);
            this.lblSocket.TabIndex = 3;
            this.lblSocket.Text = "Socket:";
            // 
            // lblNuclee
            // 
            this.lblNuclee.AutoSize = true;
            this.lblNuclee.Location = new System.Drawing.Point(129, 170);
            this.lblNuclee.Name = "lblNuclee";
            this.lblNuclee.Size = new System.Drawing.Size(44, 13);
            this.lblNuclee.TabIndex = 4;
            this.lblNuclee.Text = "Nuclee:";
            // 
            // lblFrecventa
            // 
            this.lblFrecventa.AutoSize = true;
            this.lblFrecventa.Location = new System.Drawing.Point(129, 206);
            this.lblFrecventa.Name = "lblFrecventa";
            this.lblFrecventa.Size = new System.Drawing.Size(58, 13);
            this.lblFrecventa.TabIndex = 5;
            this.lblFrecventa.Text = "Frecventa:";
            // 
            // ProcesorControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblFrecventa);
            this.Controls.Add(this.lblNuclee);
            this.Controls.Add(this.lblSocket);
            this.Controls.Add(this.lblPret);
            this.Controls.Add(this.lblProducator);
            this.Controls.Add(this.lblNume);
            this.Name = "ProcesorControl";
            this.Size = new System.Drawing.Size(867, 468);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblProducator;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.Label lblSocket;
        private System.Windows.Forms.Label lblNuclee;
        private System.Windows.Forms.Label lblFrecventa;
    }
}
