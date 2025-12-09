namespace CopyKeys
{
    public partial class Form1 : Form
    {
        private List<ApiKeyItem> apiKeys = new List<ApiKeyItem>();
        private bool isDarkMode = false;
        private string searchText = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadApiKeys();
            LoadSettings();
            ApplyTheme();
            RefreshList();
        }

        private void LoadApiKeys()
        {
            apiKeys = ApiKeyStorage.Load();
        }

        private void SaveApiKeys()
        {
            ApiKeyStorage.Save(apiKeys);
        }

        private void LoadSettings()
        {
            var settings = ApiKeyStorage.LoadSettings();
            isDarkMode = settings.IsDarkMode;
            toggleSwitch.Checked = isDarkMode;
        }

        private void SaveSettings()
        {
            var settings = new AppSettings { IsDarkMode = isDarkMode };
            ApiKeyStorage.SaveSettings(settings);
        }

        private void RefreshList()
        {
            flowLayoutPanel.Controls.Clear();

            var filteredKeys = string.IsNullOrWhiteSpace(searchText)
                ? apiKeys
                : apiKeys.Where(k => k.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var apiKey in filteredKeys)
            {
                var itemPanel = CreateApiKeyPanel(apiKey);
                flowLayoutPanel.Controls.Add(itemPanel);
            }

            if (filteredKeys.Count == 0 && !string.IsNullOrWhiteSpace(searchText))
            {
                var noResultsLabel = new Label
                {
                    Text = "🔍 No se encontraron resultados",
                    Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                    ForeColor = isDarkMode ? Color.FromArgb(150, 150, 150) : Color.FromArgb(120, 120, 120),
                    AutoSize = true,
                    Margin = new Padding(20, 40, 0, 0)
                };
                flowLayoutPanel.Controls.Add(noResultsLabel);
            }
        }

        private Panel CreateApiKeyPanel(ApiKeyItem apiKey)
        {
            int panelWidth = flowLayoutPanel.ClientSize.Width - 30;
            var panel = new Panel
            {
                Width = panelWidth,
                Height = 90,
                Padding = new Padding(15),
                Margin = new Padding(0, 0, 0, 12)
            };

            Color borderColor;
            bool isSearchMatch = !string.IsNullOrWhiteSpace(searchText) &&
                                 apiKey.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase);

            if (isDarkMode)
            {
                borderColor = apiKey.Color == "Red" ? Color.FromArgb(180, 70, 70) : Color.FromArgb(70, 180, 90);
                panel.BackColor = isSearchMatch ? Color.FromArgb(60, 60, 80) : Color.FromArgb(45, 45, 48);
            }
            else
            {
                borderColor = apiKey.Color == "Red" ? Color.FromArgb(239, 83, 80) : Color.FromArgb(76, 175, 80);
                panel.BackColor = isSearchMatch ? Color.FromArgb(255, 251, 230) : Color.White;
            }

            int borderWidth = isSearchMatch ? 4 : 3;
            panel.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(isSearchMatch ? Color.FromArgb(255, 193, 7) : borderColor, borderWidth))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };

            var colorIndicator = new Panel
            {
                Width = 5,
                Height = panel.Height - 30,
                Location = new Point(0, 15),
                BackColor = borderColor
            };

            var lblDescription = new Label
            {
                Text = apiKey.Description,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(20, 12),
                AutoSize = true,
                MaximumSize = new Size(panelWidth - 40, 0),
                ForeColor = isDarkMode ? Color.FromArgb(220, 220, 220) : Color.FromArgb(33, 33, 33)
            };

            int buttonAreaWidth = 108;
            var txtApiKey = new TextBox
            {
                Text = apiKey.ApiKey,
                Location = new Point(20, 40),
                Width = panelWidth - buttonAreaWidth - 30,
                ReadOnly = true,
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : Color.FromArgb(250, 250, 250),
                ForeColor = isDarkMode ? Color.FromArgb(200, 200, 200) : Color.FromArgb(66, 66, 66),
                Font = new Font("Consolas", 9F),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var btnCopy = new Button
            {
                Text = "Copiar",
                Location = new Point(txtApiKey.Right + 10, 38),
                Width = 70,
                Height = 28,
                BackColor = isDarkMode ? Color.FromArgb(0, 120, 215) : Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.Click += (s, e) => CopyToClipboard(apiKey.ApiKey);

            var btnDelete = new Button
            {
                Text = "X",
                Location = new Point(btnCopy.Right + 5, 38),
                Width = 28,
                Height = 28,
                BackColor = isDarkMode ? Color.FromArgb(180, 50, 50) : Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += (s, e) => DeleteApiKey(apiKey);

            panel.Controls.Add(colorIndicator);
            panel.Controls.Add(lblDescription);
            panel.Controls.Add(txtApiKey);
            panel.Controls.Add(btnCopy);
            panel.Controls.Add(btnDelete);

            return panel;
        }

        private void CopyToClipboard(string text)
        {
            try
            {
                Clipboard.SetText(text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al copiar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteApiKey(ApiKeyItem apiKey)
        {
            var result = MessageBox.Show(
                $"¿Está seguro de eliminar '{apiKey.Description}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                apiKeys.Remove(apiKey);
                SaveApiKeys();
                RefreshList();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddApiKeyForm())
            {
                addForm.IsDarkMode = isDarkMode;
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    var newApiKey = new ApiKeyItem
                    {
                        Description = addForm.Description,
                        ApiKey = addForm.ApiKey,
                        Color = addForm.ItemColor
                    };

                    apiKeys.Add(newApiKey);
                    SaveApiKeys();
                    RefreshList();
                }
            }
        }

        private void toggleSwitch_ToggledChanged(object? sender, EventArgs e)
        {
            isDarkMode = toggleSwitch.Checked;
            SaveSettings();
            ApplyTheme();
            RefreshList();
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            int searchWidth = Math.Min(280, Math.Max(200, panelHeader.Width - 500));
            txtSearch.Width = searchWidth;
            txtSearch.Location = new Point(201, 13);
            toggleSwitch.Location = new Point(panelHeader.Width - 134, 10);
            RefreshList();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            searchText = txtSearch.Text.Trim();
            RefreshList();
        }

        private void ApplyTheme()
        {
            if (isDarkMode)
            {
                this.BackColor = Color.FromArgb(30, 30, 30);
                panelHeader.BackColor = Color.FromArgb(37, 37, 38);
                lblTitle.ForeColor = Color.FromArgb(220, 220, 220);
                txtSearch.BackColor = Color.FromArgb(30, 30, 30);
                txtSearch.ForeColor = Color.FromArgb(220, 220, 220);
                flowLayoutPanel.BackColor = Color.FromArgb(30, 30, 30);
                btnAdd.BackColor = Color.FromArgb(0, 120, 215);
                btnAdd.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.FromArgb(245, 245, 245);
                panelHeader.BackColor = Color.FromArgb(250, 250, 250);
                lblTitle.ForeColor = Color.FromArgb(33, 33, 33);
                txtSearch.BackColor = Color.White;
                txtSearch.ForeColor = Color.FromArgb(33, 33, 33);
                flowLayoutPanel.BackColor = Color.FromArgb(245, 245, 245);
                btnAdd.BackColor = Color.FromArgb(76, 175, 80);
                btnAdd.ForeColor = Color.White;
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Evento del título
        }
    }
}
