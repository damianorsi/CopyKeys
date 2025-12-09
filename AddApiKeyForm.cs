using System.ComponentModel;

namespace CopyKeys
{
    public partial class AddApiKeyForm : Form
    {
        public string Description { get; private set; } = string.Empty;
        public string ApiKey { get; private set; } = string.Empty;
        public string ItemColor { get; private set; } = "Green";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsDarkMode { get; set; } = false;

        private TextBox? txtDescription;
        private TextBox? txtApiKey;
        private Button? btnOk;
        private Button? btnCancel;
        private Label? lblDescription;
        private Label? lblApiKey;
        private Label? lblColor;
        private RadioButton? rbGreen;
        private RadioButton? rbRed;
        private Panel? colorPanel;

        public AddApiKeyForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblApiKey = new Label();
            txtApiKey = new TextBox();
            lblColor = new Label();
            colorPanel = new Panel();
            rbGreen = new RadioButton();
            rbRed = new RadioButton();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescription.Location = new Point(20, 20);
            lblDescription.Text = "Descripción:";

            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(20, 45);
            txtDescription.Size = new Size(460, 27);

            lblApiKey.AutoSize = true;
            lblApiKey.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblApiKey.Location = new Point(20, 90);
            lblApiKey.Text = "API Key:";

            txtApiKey.BorderStyle = BorderStyle.FixedSingle;
            txtApiKey.Font = new Font("Consolas", 9.5F);
            txtApiKey.Location = new Point(20, 115);
            txtApiKey.Multiline = true;
            txtApiKey.Size = new Size(460, 60);

            lblColor.AutoSize = true;
            lblColor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblColor.Location = new Point(20, 190);
            lblColor.Text = "Color:";

            colorPanel.Location = new Point(20, 215);
            colorPanel.Size = new Size(460, 35);

            rbGreen.AutoSize = true;
            rbGreen.Checked = true;
            rbGreen.Location = new Point(10, 7);
            rbGreen.TabStop = true;
            rbGreen.Text = "🟢 Verde";
            rbGreen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            rbRed.AutoSize = true;
            rbRed.Location = new Point(130, 7);
            rbRed.Text = "🔴 Rojo";
            rbRed.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            colorPanel.Controls.Add(rbGreen);
            colorPanel.Controls.Add(rbRed);

            btnOk.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.ForeColor = System.Drawing.Color.White;
            btnOk.Location = new Point(280, 270);
            btnOk.Size = new Size(95, 38);
            btnOk.Text = "Aceptar";
            btnOk.Click += btnOk_Click;

            btnCancel.BackColor = System.Drawing.Color.FromArgb(158, 158, 158);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new Point(385, 270);
            btnCancel.Size = new Size(95, 38);
            btnCancel.Text = "Cancelar";
            btnCancel.Click += btnCancel_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new Size(500, 330);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(colorPanel);
            Controls.Add(lblColor);
            Controls.Add(txtApiKey);
            Controls.Add(lblApiKey);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddApiKeyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar API Key";
            Shown += AddApiKeyForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        private void AddApiKeyForm_Shown(object? sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (IsDarkMode)
            {
                BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
                if (lblDescription != null) lblDescription.ForeColor = System.Drawing.Color.FromArgb(220, 220, 220);
                if (lblApiKey != null) lblApiKey.ForeColor = System.Drawing.Color.FromArgb(220, 220, 220);
                if (lblColor != null) lblColor.ForeColor = System.Drawing.Color.FromArgb(220, 220, 220);
                if (txtDescription != null)
                {
                    txtDescription.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
                    txtDescription.ForeColor = System.Drawing.Color.FromArgb(220, 220, 220);
                }
                if (txtApiKey != null)
                {
                    txtApiKey.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
                    txtApiKey.ForeColor = System.Drawing.Color.FromArgb(220, 220, 220);
                }
                if (rbGreen != null) rbGreen.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
                if (rbRed != null) rbRed.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
                if (colorPanel != null) colorPanel.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
                if (btnOk != null) btnOk.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
                if (btnCancel != null) btnCancel.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            }
            else
            {
                BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
                if (lblDescription != null) lblDescription.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                if (lblApiKey != null) lblApiKey.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                if (lblColor != null) lblColor.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                if (txtDescription != null)
                {
                    txtDescription.BackColor = System.Drawing.Color.White;
                    txtDescription.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                }
                if (txtApiKey != null)
                {
                    txtApiKey.BackColor = System.Drawing.Color.White;
                    txtApiKey.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                }
                if (rbGreen != null) rbGreen.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                if (rbRed != null) rbRed.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
                if (colorPanel != null) colorPanel.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
                if (btnOk != null) btnOk.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
                if (btnCancel != null) btnCancel.BackColor = System.Drawing.Color.FromArgb(158, 158, 158);
            }
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (txtDescription != null && string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Por favor ingrese una descripción", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return;
            }

            if (txtApiKey != null && string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                MessageBox.Show("Por favor ingrese una API Key", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApiKey.Focus();
                return;
            }

            if (txtDescription != null) Description = txtDescription.Text.Trim();
            if (txtApiKey != null) ApiKey = txtApiKey.Text.Trim();
            if (rbGreen != null) ItemColor = rbGreen.Checked ? "Green" : "Red";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
