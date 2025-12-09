using System.ComponentModel;

namespace CopyKeys
{
    public partial class ImportExportForm : Form
    {
        public List<ApiKeyItem>? ImportedKeys { get; private set; }
        private List<ApiKeyItem> currentKeys;
        
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsDarkMode { get; set; } = false;

        private TextBox? txtJson;
        private Button? btnImport;
        private Button? btnExport;
        private Button? btnClose;
        private Label? lblTitle;
        private Label? lblInstructions;

        public ImportExportForm(List<ApiKeyItem> apiKeys)
        {
            currentKeys = apiKeys;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblInstructions = new Label();
            txtJson = new TextBox();
            btnImport = new Button();
            btnExport = new Button();
            btnClose = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Text = "Importar / Exportar API Keys";

            // lblInstructions
            lblInstructions.AutoSize = true;
            lblInstructions.Font = new Font("Segoe UI", 9F);
            lblInstructions.Location = new Point(20, 55);
            lblInstructions.MaximumSize = new Size(660, 0);
            lblInstructions.Text = "Exporta tus claves en formato JSON o importa claves desde un archivo JSON. El formato debe ser un array de objetos con Description, ApiKey y Color.";

            // txtJson
            txtJson.BorderStyle = BorderStyle.FixedSingle;
            txtJson.Font = new Font("Consolas", 9F);
            txtJson.Location = new Point(20, 95);
            txtJson.Multiline = true;
            txtJson.Name = "txtJson";
            txtJson.ScrollBars = ScrollBars.Both;
            txtJson.Size = new Size(660, 340);
            txtJson.TabIndex = 0;
            txtJson.WordWrap = false;

            // btnExport
            btnExport.BackColor = Color.FromArgb(33, 150, 243);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(20, 450);
            btnExport.Size = new Size(150, 40);
            btnExport.TabIndex = 1;
            btnExport.Text = "Exportar";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;

            // btnImport
            btnImport.BackColor = Color.FromArgb(76, 175, 80);
            btnImport.Cursor = Cursors.Hand;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnImport.ForeColor = Color.White;
            btnImport.Location = new Point(185, 450);
            btnImport.Size = new Size(150, 40);
            btnImport.TabIndex = 2;
            btnImport.Text = "Importar";
            btnImport.UseVisualStyleBackColor = false;
            btnImport.Click += btnImport_Click;

            // btnClose
            btnClose.BackColor = Color.FromArgb(158, 158, 158);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(530, 450);
            btnClose.Size = new Size(150, 40);
            btnClose.TabIndex = 3;
            btnClose.Text = "Cerrar";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // ImportExportForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 250, 250);
            ClientSize = new Size(700, 510);
            Controls.Add(btnClose);
            Controls.Add(btnImport);
            Controls.Add(btnExport);
            Controls.Add(txtJson);
            Controls.Add(lblInstructions);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ImportExportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Importar / Exportar";
            Shown += ImportExportForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        private void ImportExportForm_Shown(object? sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (IsDarkMode)
            {
                BackColor = Color.FromArgb(37, 37, 38);
                if (lblTitle != null) lblTitle.ForeColor = Color.FromArgb(220, 220, 220);
                if (lblInstructions != null) lblInstructions.ForeColor = Color.FromArgb(200, 200, 200);
                if (txtJson != null)
                {
                    txtJson.BackColor = Color.FromArgb(30, 30, 30);
                    txtJson.ForeColor = Color.FromArgb(220, 220, 220);
                }
                if (btnExport != null) btnExport.BackColor = Color.FromArgb(0, 120, 215);
                if (btnImport != null) btnImport.BackColor = Color.FromArgb(0, 150, 136);
                if (btnClose != null) btnClose.BackColor = Color.FromArgb(80, 80, 80);
            }
            else
            {
                BackColor = Color.FromArgb(250, 250, 250);
                if (lblTitle != null) lblTitle.ForeColor = Color.FromArgb(33, 33, 33);
                if (lblInstructions != null) lblInstructions.ForeColor = Color.FromArgb(66, 66, 66);
                if (txtJson != null)
                {
                    txtJson.BackColor = Color.White;
                    txtJson.ForeColor = Color.FromArgb(33, 33, 33);
                }
                if (btnExport != null) btnExport.BackColor = Color.FromArgb(33, 150, 243);
                if (btnImport != null) btnImport.BackColor = Color.FromArgb(76, 175, 80);
                if (btnClose != null) btnClose.BackColor = Color.FromArgb(158, 158, 158);
            }
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(currentKeys, new System.Text.Json.JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                
                if (txtJson != null)
                {
                    txtJson.Text = json;
                }

                MessageBox.Show(
                    $"Se han exportado {currentKeys.Count} API Key(s) en formato JSON.\n\nPuedes copiar el contenido y guardarlo en un archivo.",
                    "Exportación Exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al exportar: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnImport_Click(object? sender, EventArgs e)
        {
            if (txtJson == null || string.IsNullOrWhiteSpace(txtJson.Text))
            {
                MessageBox.Show(
                    "Por favor ingresa el JSON con las API Keys a importar.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                var importedList = System.Text.Json.JsonSerializer.Deserialize<List<ApiKeyItem>>(txtJson.Text);
                
                if (importedList == null || importedList.Count == 0)
                {
                    MessageBox.Show(
                        "El JSON no contiene claves válidas para importar.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Validar que cada item tenga los campos requeridos
                foreach (var item in importedList)
                {
                    if (string.IsNullOrWhiteSpace(item.Description) || string.IsNullOrWhiteSpace(item.ApiKey))
                    {
                        MessageBox.Show(
                            "Una o más claves en el JSON no tienen Descripción o ApiKey válidos.",
                            "Validación",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    // Asegurar que Color tenga un valor válido
                    if (string.IsNullOrWhiteSpace(item.Color))
                    {
                        item.Color = "Green";
                    }
                }

                var result = MessageBox.Show(
                    $"¿Deseas importar {importedList.Count} API Key(s)?\n\nEsto se agregará a tus claves existentes.",
                    "Confirmar Importación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    ImportedKeys = importedList;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                MessageBox.Show(
                    $"El formato JSON no es válido:\n\n{ex.Message}",
                    "Error de Formato",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al importar: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
