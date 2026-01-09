namespace IstanbulMapProjesi
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.searchControl2 = new DevExpress.XtraEditors.SearchControl();
            this.gridControl2 = new DevExpress.XtraGrid.GridControl();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnKartim = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnYolTarifi = new DevExpress.XtraEditors.SimpleButton();
            this.textEdit2 = new DevExpress.XtraEditors.TextEdit();
            this.textEdit1 = new DevExpress.XtraEditors.TextEdit();
            this.txtNereye = new DevExpress.XtraEditors.LabelControl();
            this.txtNereden = new DevExpress.XtraEditors.LabelControl();
            this.btnSeferSaatleri = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.searchControl2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // searchControl2
            // 
            this.searchControl2.Client = this.gridControl2;
            this.searchControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchControl2.Location = new System.Drawing.Point(0, 0);
            this.searchControl2.Name = "searchControl2";
            this.searchControl2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Repository.ClearButton(),
            new DevExpress.XtraEditors.Repository.SearchButton()});
            this.searchControl2.Properties.Client = this.gridControl2;
            this.searchControl2.Size = new System.Drawing.Size(800, 22);
            this.searchControl2.TabIndex = 0;
            // 
            // gridControl2
            // 
            this.gridControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl2.Location = new System.Drawing.Point(0, 0);
            this.gridControl2.MainView = this.gridView2;
            this.gridControl2.Name = "gridControl2";
            this.gridControl2.Size = new System.Drawing.Size(800, 450);
            this.gridControl2.TabIndex = 1;
            this.gridControl2.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView2});
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gridView2.GridControl = this.gridControl2;
            this.gridView2.Name = "gridView2";
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "gridColumn1";
            this.gridColumn1.MinWidth = 25;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 94;
            // 
            // btnKartim
            // 
            this.btnKartim.Location = new System.Drawing.Point(453, 41);
            this.btnKartim.Name = "btnKartim";
            this.btnKartim.Size = new System.Drawing.Size(168, 36);
            this.btnKartim.TabIndex = 2;
            this.btnKartim.Text = "İSTANBULKARTIM";
            this.btnKartim.Click += new System.EventHandler(this.btnKartim_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.btnSeferSaatleri);
            this.panelControl1.Controls.Add(this.btnYolTarifi);
            this.panelControl1.Controls.Add(this.btnKartim);
            this.panelControl1.Controls.Add(this.textEdit2);
            this.panelControl1.Controls.Add(this.textEdit1);
            this.panelControl1.Controls.Add(this.txtNereye);
            this.panelControl1.Controls.Add(this.txtNereden);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl1.Location = new System.Drawing.Point(0, 350);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(800, 100);
            this.panelControl1.TabIndex = 3;
            // 
            // btnYolTarifi
            // 
            this.btnYolTarifi.Location = new System.Drawing.Point(324, 48);
            this.btnYolTarifi.Name = "btnYolTarifi";
            this.btnYolTarifi.Size = new System.Drawing.Size(94, 29);
            this.btnYolTarifi.TabIndex = 4;
            this.btnYolTarifi.Text = "TARİF ET";
            this.btnYolTarifi.Click += new System.EventHandler(this.btnYolTarifi_Click);
            // 
            // textEdit2
            // 
            this.textEdit2.Location = new System.Drawing.Point(169, 55);
            this.textEdit2.Name = "textEdit2";
            this.textEdit2.Size = new System.Drawing.Size(125, 22);
            this.textEdit2.TabIndex = 3;
            // 
            // textEdit1
            // 
            this.textEdit1.Location = new System.Drawing.Point(24, 55);
            this.textEdit1.Name = "textEdit1";
            this.textEdit1.Size = new System.Drawing.Size(125, 22);
            this.textEdit1.TabIndex = 2;
            // 
            // txtNereye
            // 
            this.txtNereye.Location = new System.Drawing.Point(169, 33);
            this.txtNereye.Name = "txtNereye";
            this.txtNereye.Size = new System.Drawing.Size(40, 16);
            this.txtNereye.TabIndex = 1;
            this.txtNereye.Text = "Nereye";
            // 
            // txtNereden
            // 
            this.txtNereden.Location = new System.Drawing.Point(24, 33);
            this.txtNereden.Name = "txtNereden";
            this.txtNereden.Size = new System.Drawing.Size(48, 16);
            this.txtNereden.TabIndex = 0;
            this.txtNereden.Text = "Nereden";
            // 
            // btnSeferSaatleri
            // 
            this.btnSeferSaatleri.Location = new System.Drawing.Point(649, 44);
            this.btnSeferSaatleri.Name = "btnSeferSaatleri";
            this.btnSeferSaatleri.Size = new System.Drawing.Size(117, 33);
            this.btnSeferSaatleri.TabIndex = 5;
            this.btnSeferSaatleri.Text = "SEFER SAATLERİNİ GÖSTER";
            this.btnSeferSaatleri.Click += new System.EventHandler(this.btnSeferSaatleri_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.searchControl2);
            this.Controls.Add(this.gridControl2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.searchControl2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SearchControl searchControl2;
        private DevExpress.XtraGrid.GridControl gridControl2;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraEditors.SimpleButton btnKartim;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.LabelControl txtNereye;
        private DevExpress.XtraEditors.LabelControl txtNereden;
        private DevExpress.XtraEditors.SimpleButton btnYolTarifi;
        private DevExpress.XtraEditors.SimpleButton btnSeferSaatleri;
    }
}

