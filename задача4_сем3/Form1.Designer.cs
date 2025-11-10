namespace SortingAlgorithmsAnalyzer
{
    partial class MainForm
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
            this.cmbTestDataGroup = new System.Windows.Forms.ComboBox();
            this.cmbAlgorithmGroup = new System.Windows.Forms.ComboBox();
            this.btnGenerateArrays = new System.Windows.Forms.Button();
            this.btnRunTests = new System.Windows.Forms.Button();
            this.btnSaveResults = new System.Windows.Forms.Button();
            this.zedGraphControl = new ZedGraph.ZedGraphControl();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblTestData = new System.Windows.Forms.Label();
            this.lblAlgorithms = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBoxControls = new System.Windows.Forms.GroupBox();
            this.groupBoxGraph = new System.Windows.Forms.GroupBox();
            this.statusStrip.SuspendLayout();
            this.groupBoxControls.SuspendLayout();
            this.groupBoxGraph.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbTestDataGroup
            // 
            this.cmbTestDataGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTestDataGroup.FormattingEnabled = true;
            this.cmbTestDataGroup.Location = new System.Drawing.Point(120, 25);
            this.cmbTestDataGroup.Name = "cmbTestDataGroup";
            this.cmbTestDataGroup.Size = new System.Drawing.Size(200, 23);
            this.cmbTestDataGroup.TabIndex = 0;
            // 
            // cmbAlgorithmGroup
            // 
            this.cmbAlgorithmGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithmGroup.FormattingEnabled = true;
            this.cmbAlgorithmGroup.Location = new System.Drawing.Point(120, 55);
            this.cmbAlgorithmGroup.Name = "cmbAlgorithmGroup";
            this.cmbAlgorithmGroup.Size = new System.Drawing.Size(200, 23);
            this.cmbAlgorithmGroup.TabIndex = 1;
            // 
            // btnGenerateArrays
            // 
            this.btnGenerateArrays.Location = new System.Drawing.Point(350, 25);
            this.btnGenerateArrays.Name = "btnGenerateArrays";
            this.btnGenerateArrays.Size = new System.Drawing.Size(150, 23);
            this.btnGenerateArrays.TabIndex = 2;
            this.btnGenerateArrays.Text = "Сгенерировать массивы";
            this.btnGenerateArrays.UseVisualStyleBackColor = true;
            this.btnGenerateArrays.Click += new System.EventHandler(this.btnGenerateArrays_Click);
            // 
            // btnRunTests
            // 
            this.btnRunTests.Location = new System.Drawing.Point(350, 55);
            this.btnRunTests.Name = "btnRunTests";
            this.btnRunTests.Size = new System.Drawing.Size(150, 23);
            this.btnRunTests.TabIndex = 3;
            this.btnRunTests.Text = "Запустить тесты";
            this.btnRunTests.UseVisualStyleBackColor = true;
            this.btnRunTests.Click += new System.EventHandler(this.btnRunTests_Click);
            // 
            // btnSaveResults
            // 
            this.btnSaveResults.Location = new System.Drawing.Point(520, 25);
            this.btnSaveResults.Name = "btnSaveResults";
            this.btnSaveResults.Size = new System.Drawing.Size(150, 53);
            this.btnSaveResults.TabIndex = 4;
            this.btnSaveResults.Text = "Сохранить результаты";
            this.btnSaveResults.UseVisualStyleBackColor = true;
            this.btnSaveResults.Click += new System.EventHandler(this.btnSaveResults_Click);
            // 
            // zedGraphControl
            // 
            this.zedGraphControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zedGraphControl.Location = new System.Drawing.Point(3, 19);
            this.zedGraphControl.Name = "zedGraphControl";
            this.zedGraphControl.ScrollGrace = 0D;
            this.zedGraphControl.ScrollMaxX = 0D;
            this.zedGraphControl.ScrollMaxY = 0D;
            this.zedGraphControl.ScrollMaxY2 = 0D;
            this.zedGraphControl.ScrollMinX = 0D;
            this.zedGraphControl.ScrollMinY = 0D;
            this.zedGraphControl.ScrollMinY2 = 0D;
            this.zedGraphControl.Size = new System.Drawing.Size(874, 431);
            this.zedGraphControl.TabIndex = 5;
            // 
            // progressBar
            // 
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar.Location = new System.Drawing.Point(3, 450);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(874, 20);
            this.progressBar.TabIndex = 6;
            this.progressBar.Visible = false;
            // 
            // lblTestData
            // 
            this.lblTestData.AutoSize = true;
            this.lblTestData.Location = new System.Drawing.Point(15, 28);
            this.lblTestData.Name = "lblTestData";
            this.lblTestData.Size = new System.Drawing.Size(99, 15);
            this.lblTestData.TabIndex = 7;
            this.lblTestData.Text = "Тестовые данные:";
            // 
            // lblAlgorithms
            // 
            this.lblAlgorithms.AutoSize = true;
            this.lblAlgorithms.Location = new System.Drawing.Point(6, 58);
            this.lblAlgorithms.Name = "lblAlgorithms";
            this.lblAlgorithms.Size = new System.Drawing.Size(108, 15);
            this.lblAlgorithms.TabIndex = 8;
            this.lblAlgorithms.Text = "Группа алгоритмов:";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 639);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(884, 22);
            this.statusStrip.TabIndex = 9;
            this.statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(169, 17);
            this.toolStripStatusLabel.Text = "Готов к работе с приложением";
            // 
            // groupBoxControls
            // 
            this.groupBoxControls.Controls.Add(this.lblTestData);
            this.groupBoxControls.Controls.Add(this.cmbTestDataGroup);
            this.groupBoxControls.Controls.Add(this.lblAlgorithms);
            this.groupBoxControls.Controls.Add(this.cmbAlgorithmGroup);
            this.groupBoxControls.Controls.Add(this.btnSaveResults);
            this.groupBoxControls.Controls.Add(this.btnGenerateArrays);
            this.groupBoxControls.Controls.Add(this.btnRunTests);
            this.groupBoxControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxControls.Location = new System.Drawing.Point(0, 0);
            this.groupBoxControls.Name = "groupBoxControls";
            this.groupBoxControls.Size = new System.Drawing.Size(884, 90);
            this.groupBoxControls.TabIndex = 10;
            this.groupBoxControls.TabStop = false;
            this.groupBoxControls.Text = "Управление тестированием";
            // 
            // groupBoxGraph
            // 
            this.groupBoxGraph.Controls.Add(this.zedGraphControl);
            this.groupBoxGraph.Controls.Add(this.progressBar);
            this.groupBoxGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxGraph.Location = new System.Drawing.Point(0, 90);
            this.groupBoxGraph.Name = "groupBoxGraph";
            this.groupBoxGraph.Size = new System.Drawing.Size(884, 549);
            this.groupBoxGraph.TabIndex = 11;
            this.groupBoxGraph.TabStop = false;
            this.groupBoxGraph.Text = "Графики эффективности алгоритмов";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 661);
            this.Controls.Add(this.groupBoxGraph);
            this.Controls.Add(this.groupBoxControls);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Анализатор алгоритмов сортировки";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.groupBoxControls.ResumeLayout(false);
            this.groupBoxControls.PerformLayout();
            this.groupBoxGraph.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();



        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTestDataGroup;
        private System.Windows.Forms.ComboBox cmbAlgorithmGroup;
        private System.Windows.Forms.Button btnGenerateArrays;
        private System.Windows.Forms.Button btnRunTests;
        private System.Windows.Forms.Button btnSaveResults;
        private ZedGraph.ZedGraphControl zedGraphControl;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblTestData;
        private System.Windows.Forms.Label lblAlgorithms;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.GroupBox groupBoxControls;
        private System.Windows.Forms.GroupBox groupBoxGraph;
    }
}