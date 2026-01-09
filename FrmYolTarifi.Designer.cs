namespace IstanbulMapProjesi
{
    partial class FrmYolTarifi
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
            this.btnBul = new DevExpress.XtraEditors.SimpleButton();
            this.txtNereye = new DevExpress.XtraEditors.TextEdit();
            this.txtNereden = new DevExpress.XtraEditors.TextEdit();
            this.panelMain = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.header)).BeginInit();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.contentCard)).BeginInit();
            this.contentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNereye.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNereden.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMain)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseTextOptions = true;
            this.lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitle.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            // 
            // header
            // 
            this.header.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.header.Appearance.Options.UseBackColor = true;
            this.header.Size = new System.Drawing.Size(700, 64);
            // 
            // contentCard
            // 
            this.contentCard.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.contentCard.Appearance.Options.UseBackColor = true;
            this.contentCard.Controls.Add(this.panelMain);
            this.contentCard.Padding = new System.Windows.Forms.Padding(16, 18, 16, 18);
            this.contentCard.Size = new System.Drawing.Size(700, 386);
            // 
            // btnBul
            // 
            this.btnBul.Location = new System.Drawing.Point(400, 39);
            this.btnBul.Name = "btnBul";
            this.btnBul.Size = new System.Drawing.Size(82, 29);
            this.btnBul.TabIndex = 2;
            this.btnBul.Text = "Tarif et";
            this.btnBul.Click += new System.EventHandler(this.btnBul_Click);
            // 
            // txtNereye
            // 
            this.txtNereye.Location = new System.Drawing.Point(242, 43);
            this.txtNereye.Name = "txtNereye";
            this.txtNereye.Size = new System.Drawing.Size(107, 22);
            this.txtNereye.TabIndex = 1;
            // 
            // txtNereden
            // 
            this.txtNereden.Location = new System.Drawing.Point(69, 43);
            this.txtNereden.Name = "txtNereden";
            this.txtNereden.Size = new System.Drawing.Size(107, 22);
            this.txtNereden.TabIndex = 0;
            // 
            // panelMain
            // 
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(16, 18);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(668, 350);
            this.panelMain.TabIndex = 0;
            // 
            // FrmYolTarifi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.btnBul);
            this.Controls.Add(this.txtNereye);
            this.Controls.Add(this.txtNereden);
            this.Name = "FrmYolTarifi";
            this.Text = "FrmYolTarifi";
            this.Controls.SetChildIndex(this.txtNereden, 0);
            this.Controls.SetChildIndex(this.txtNereye, 0);
            this.Controls.SetChildIndex(this.btnBul, 0);
            this.Controls.SetChildIndex(this.header, 0);
            this.Controls.SetChildIndex(this.contentCard, 0);
            ((System.ComponentModel.ISupportInitialize)(this.header)).EndInit();
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.contentCard)).EndInit();
            this.contentCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtNereye.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNereden.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtNereden;
        private DevExpress.XtraEditors.TextEdit txtNereye;
        private DevExpress.XtraEditors.SimpleButton btnBul;
        private DevExpress.XtraEditors.PanelControl panelMain;
    }
}