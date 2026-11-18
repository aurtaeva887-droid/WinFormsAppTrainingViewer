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

        private void InitializeComponent()
        {
            panelTop = new Panel();
            btnLoadJson = new Button();
            splitContainerMain = new SplitContainer();
            splitContainerTop = new SplitContainer();
            dgvWorkouts = new DataGridView();
            grpInfo = new GroupBox();
            lblDetails = new Label();
            grpData = new GroupBox();
            dgvSpeedDetails = new DataGridView();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerTop).BeginInit();
            splitContainerTop.Panel1.SuspendLayout();
            splitContainerTop.Panel2.SuspendLayout();
            splitContainerTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).BeginInit();
            grpInfo.SuspendLayout();
            grpData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSpeedDetails).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnLoadJson);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(950, 40);
            panelTop.TabIndex = 0;
            // 
            // btnLoadJson
            // 
            btnLoadJson.Dock = DockStyle.Left;
            btnLoadJson.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadJson.Location = new Point(0, 0);
            btnLoadJson.Name = "btnLoadJson";
            btnLoadJson.Size = new Size(200, 40);
            btnLoadJson.TabIndex = 0;
            btnLoadJson.Text = "Загрузить JSON в базу";
            btnLoadJson.UseVisualStyleBackColor = true;
            // 
            // splitContainerMain
            // 
            splitContainerMain.Dock = DockStyle.Fill;
            splitContainerMain.Location = new Point(0, 40);
            splitContainerMain.Name = "splitContainerMain";
            splitContainerMain.Orientation = Orientation.Horizontal;
            // 
            // splitContainerMain.Panel1
            // 
            splitContainerMain.Panel1.Controls.Add(splitContainerTop);
            // 
            // splitContainerMain.Panel2
            // 
            splitContainerMain.Panel2.Controls.Add(grpData);
            splitContainerMain.Size = new Size(950, 610);
            splitContainerMain.SplitterDistance = 300;
            splitContainerMain.TabIndex = 1;
            // 
            // splitContainerTop
            // 
            splitContainerTop.Dock = DockStyle.Fill;
            splitContainerTop.Location = new Point(0, 0);
            splitContainerTop.Name = "splitContainerTop";
            // 
            // splitContainerTop.Panel1
            // 
            splitContainerTop.Panel1.Controls.Add(dgvWorkouts);
            // 
            // splitContainerTop.Panel2
            // 
            splitContainerTop.Panel2.Controls.Add(grpInfo);
            splitContainerTop.Size = new Size(950, 300);
            splitContainerTop.SplitterDistance = 550;
            splitContainerTop.TabIndex = 0;
            // 
            // dgvWorkouts
            // 
            dgvWorkouts.AllowUserToAddRows = false;
            dgvWorkouts.AllowUserToDeleteRows = false;
            dgvWorkouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkouts.BackgroundColor = Color.White;
            dgvWorkouts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWorkouts.Dock = DockStyle.Fill;
            dgvWorkouts.Location = new Point(0, 0);
            dgvWorkouts.MultiSelect = false;
            dgvWorkouts.Name = "dgvWorkouts";
            dgvWorkouts.ReadOnly = true;
            dgvWorkouts.RowHeadersVisible = false;
            dgvWorkouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkouts.Size = new Size(550, 300);
            dgvWorkouts.TabIndex = 0;
            // 
            // grpInfo
            // 
            grpInfo.Controls.Add(lblDetails);
            grpInfo.Dock = DockStyle.Fill;
            grpInfo.Location = new Point(0, 0);
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding(10);
            grpInfo.Size = new Size(396, 300);
            grpInfo.TabIndex = 1;
            grpInfo.TabStop = false;
            grpInfo.Text = "Общая информация";
            // 
            // lblDetails
            // 
            lblDetails.Dock = DockStyle.Fill;
            lblDetails.Font = new Font("Segoe UI", 10F);
            lblDetails.Location = new Point(10, 26);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(376, 264);
            lblDetails.TabIndex = 0;
            lblDetails.Text = "Выберите тренировку слева...";
            // 
            // grpData
            // 
            grpData.Controls.Add(dgvSpeedDetails);
            grpData.Dock = DockStyle.Fill;
            grpData.Location = new Point(0, 0);
            grpData.Name = "grpData";
            grpData.Size = new Size(950, 306);
            grpData.TabIndex = 1;
            grpData.TabStop = false;
            grpData.Text = "Данные о тренировке";
            // 
            // dgvSpeedDetails
            // 
            dgvSpeedDetails.AllowUserToAddRows = false;
            dgvSpeedDetails.AllowUserToDeleteRows = false;
            dgvSpeedDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSpeedDetails.BackgroundColor = Color.White;
            dgvSpeedDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSpeedDetails.Dock = DockStyle.Fill;
            dgvSpeedDetails.Location = new Point(3, 19);
            dgvSpeedDetails.MultiSelect = false;
            dgvSpeedDetails.Name = "dgvSpeedDetails";
            dgvSpeedDetails.ReadOnly = true;
            dgvSpeedDetails.RowHeadersVisible = false;
            dgvSpeedDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSpeedDetails.Size = new Size(944, 284);
            dgvSpeedDetails.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 650);
            Controls.Add(splitContainerMain);
            Controls.Add(panelTop);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "База данных тренировок";
            //Load += MainForm_Load;
            panelTop.ResumeLayout(false);
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            splitContainerTop.Panel1.ResumeLayout(false);
            splitContainerTop.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerTop).EndInit();
            splitContainerTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).EndInit();
            grpInfo.ResumeLayout(false);
            grpData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSpeedDetails).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnLoadJson;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.SplitContainer splitContainerTop;
        private System.Windows.Forms.DataGridView dgvWorkouts;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.DataGridView dgvSpeedDetails;
    }
}