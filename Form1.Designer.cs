namespace CopyKeys
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            flowLayoutPanel = new FlowLayoutPanel();
            btnAdd = new Button();
            toggleSwitch = new ToggleSwitch();
            panelHeader = new Panel();
            txtSearch = new TextBox();
            lblTitle = new Label();
            btnImportExport = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.BackColor = Color.White;
            flowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel.Location = new Point(18, 60);
            flowLayoutPanel.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Padding = new Padding(4, 4, 4, 4);
            flowLayoutPanel.Size = new Size(665, 225);
            flowLayoutPanel.TabIndex = 0;
            flowLayoutPanel.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(76, 175, 80);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(18, 296);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(665, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "+ Agregar Nueva API Key";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // toggleSwitch
            // 
            toggleSwitch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            toggleSwitch.Checked = false;
            toggleSwitch.Cursor = Cursors.Hand;
            toggleSwitch.Location = new Point(561, 10);
            toggleSwitch.Margin = new Padding(3, 2, 3, 2);
            toggleSwitch.Name = "toggleSwitch";
            toggleSwitch.Size = new Size(122, 26);
            toggleSwitch.TabIndex = 1;
            toggleSwitch.ToggledChanged += toggleSwitch_ToggledChanged;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(250, 250, 250);
            panelHeader.Controls.Add(btnImportExport);
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(toggleSwitch);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(3, 2, 3, 2);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(700, 45);
            panelHeader.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(201, 13);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Buscar...";
            txtSearch.Size = new Size(207, 23);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(151, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔑 CopyKeys";
            lblTitle.Click += lblTitle_Click;
            // 
            // btnImportExport
            // 
            btnImportExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImportExport.BackColor = Color.FromArgb(103, 58, 183);
            btnImportExport.Cursor = Cursors.Hand;
            btnImportExport.FlatAppearance.BorderSize = 0;
            btnImportExport.FlatStyle = FlatStyle.Flat;
            btnImportExport.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnImportExport.ForeColor = Color.White;
            btnImportExport.Location = new Point(431, 8);
            btnImportExport.Name = "btnImportExport";
            btnImportExport.Size = new Size(120, 30);
            btnImportExport.TabIndex = 4;
            btnImportExport.Text = "📦 Import/Export";
            btnImportExport.UseVisualStyleBackColor = false;
            btnImportExport.Click += btnImportExport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(700, 345);
            Controls.Add(panelHeader);
            Controls.Add(btnAdd);
            Controls.Add(flowLayoutPanel);
            try 
            { 
                Icon = new Icon("CopyKeyLogo.ico"); 
            } 
            catch 
            { 
                // Si no encuentra el icono, continuar sin error
            }
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(527, 310);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CopyKeys";
            Load += Form1_Load;
            Resize += Form1_Resize;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel;
        private Button btnAdd;
        private ToggleSwitch toggleSwitch;
        private Panel panelHeader;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnImportExport;
    }
}