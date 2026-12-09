namespace WinFormsAppTrainingViewer
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnLoadJson = new System.Windows.Forms.Button();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.splitContainerTop = new System.Windows.Forms.SplitContainer();
            this.dgvWorkouts = new System.Windows.Forms.DataGridView();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.grpData = new System.Windows.Forms.GroupBox();
            this.dgvSpeedDetails = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerTop)).BeginInit();
            this.splitContainerTop.Panel1.SuspendLayout();
            this.splitContainerTop.Panel2.SuspendLayout();
            this.splitContainerTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkouts)).BeginInit();
            this.grpInfo.SuspendLayout();
            this.grpData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpeedDetails)).BeginInit();
            this.SuspendLayout();

            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnLoadJson);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(950, 40);
            this.panelTop.TabIndex = 0;

            // 
            // btnLoadJson
            // 
            this.btnLoadJson.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnLoadJson.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadJson.Location = new System.Drawing.Point(0, 0);
            this.btnLoadJson.Name = "btnLoadJson";
            this.btnLoadJson.Size = new System.Drawing.Size(200, 40);
            this.btnLoadJson.TabIndex = 0;
            this.btnLoadJson.Text = "Загрузить файл в базу";
            this.btnLoadJson.UseVisualStyleBackColor = true;

            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 40);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal;

            // splitContainerMain.Panel1
            this.splitContainerMain.Panel1.Controls.Add(this.splitContainerTop);

            // splitContainerMain.Panel2
            this.splitContainerMain.Panel2.Controls.Add(this.grpData);
            this.splitContainerMain.Size = new System.Drawing.Size(950, 610);
            this.splitContainerMain.SplitterDistance = 300;
            this.splitContainerMain.TabIndex = 1;

            // 
            // splitContainerTop
            // 
            this.splitContainerTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerTop.Location = new System.Drawing.Point(0, 0);
            this.splitContainerTop.Name = "splitContainerTop";

            // splitContainerTop.Panel1
            this.splitContainerTop.Panel1.Controls.Add(this.dgvWorkouts);

            // splitContainerTop.Panel2
            this.splitContainerTop.Panel2.Controls.Add(this.grpInfo);
            this.splitContainerTop.Size = new System.Drawing.Size(950, 300);
            this.splitContainerTop.SplitterDistance = 550;
            this.splitContainerTop.TabIndex = 0;

            // 
            // dgvWorkouts
            // 
            this.dgvWorkouts.AllowUserToAddRows = false;
            this.dgvWorkouts.AllowUserToDeleteRows = false;
            this.dgvWorkouts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWorkouts.BackgroundColor = System.Drawing.Color.White;
            this.dgvWorkouts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkouts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWorkouts.Location = new System.Drawing.Point(0, 0);
            this.dgvWorkouts.MultiSelect = false;
            this.dgvWorkouts.Name = "dgvWorkouts";
            this.dgvWorkouts.ReadOnly = true;
            this.dgvWorkouts.RowHeadersVisible = false;
            this.dgvWorkouts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWorkouts.Size = new System.Drawing.Size(550, 300);
            this.dgvWorkouts.TabIndex = 0;

            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblDetails);
            this.grpInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInfo.Location = new System.Drawing.Point(0, 0);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Padding = new System.Windows.Forms.Padding(10);
            this.grpInfo.Size = new System.Drawing.Size(396, 300);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Общая информация";

            // 
            // lblDetails
            // 
            this.lblDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDetails.Location = new System.Drawing.Point(10, 26);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(376, 264);
            this.lblDetails.TabIndex = 0;
            this.lblDetails.Text = "Выберите тренировку слева...";

            // 
            // grpData
            // 
            this.grpData.Controls.Add(this.dgvSpeedDetails);
            this.grpData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpData.Location = new System.Drawing.Point(0, 0);
            this.grpData.Name = "grpData";
            this.grpData.Size = new System.Drawing.Size(950, 306);
            this.grpData.TabIndex = 1;
            this.grpData.TabStop = false;
            this.grpData.Text = "Данные о тренировке";

            // 
            // dgvSpeedDetails
            // 
            this.dgvSpeedDetails.AllowUserToAddRows = false;
            this.dgvSpeedDetails.AllowUserToDeleteRows = false;
            this.dgvSpeedDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSpeedDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvSpeedDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpeedDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSpeedDetails.Location = new System.Drawing.Point(3, 19);
            this.dgvSpeedDetails.MultiSelect = false;
            this.dgvSpeedDetails.Name = "dgvSpeedDetails";
            this.dgvSpeedDetails.ReadOnly = true;
            this.dgvSpeedDetails.RowHeadersVisible = false;
            this.dgvSpeedDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSpeedDetails.Size = new System.Drawing.Size(944, 284);
            this.dgvSpeedDetails.TabIndex = 0;

            // 
            // openFileDialog1
            // 
            // ОБНОВЛЕННЫЙ ФИЛЬТР ДЛЯ ПР №5:
            this.openFileDialog1.Filter = "Файлы тренировок (*.json;*.fit)|*.json;*.fit|JSON files (*.json)|*.json|FIT files (*.fit)|*.fit|Все файлы (*.*)|*.*";

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 650);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.panelTop);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "База данных тренировок";

            this.panelTop.ResumeLayout(false);
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.splitContainerTop.Panel1.ResumeLayout(false);
            this.splitContainerTop.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerTop)).EndInit();
            this.splitContainerTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkouts)).EndInit();
            this.grpInfo.ResumeLayout(false);
            this.grpData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpeedDetails)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnLoadJson;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.SplitContainer splitContainerTop;
        private System.Windows.Forms.DataGridView dgvWorkouts;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.DataGridView dgvSpeedDetails;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}