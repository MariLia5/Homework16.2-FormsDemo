using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormsDemo
{
    public partial class Form1 : Form
    {
        private Settings currentSettings;
        private string settingsFilePath = "settings.xml";

        public Form1()
        {
            InitializeComponent();
            LoadSettings();
            UpdateUI();
        }

        private void InitializeComponent()
        {
            this.Text = "FormsDemo - Настройки";
            this.Size = new Size(400, 300);

            var themeLabel = new Label
            {
                Text = "Тема: ",
                Location = new Point(20, 20),
                AutoSize = true
            };

            var fontSizeLabel = new Label
            {
                Text = "Размер шрифта: ",
                Location = new Point(20, 50),
                AutoSize = true
            };

            var notificationsCheckBox = new CheckBox
            {
                Text = "Уведомления включены",
                Location = new Point(20, 80),
                AutoSize = true,
                Enabled = false
            };

            var detailsButton = new Button
            {
                Text = "Детальные настройки",
                Location = new Point(20, 120),
                Size = new Size(150, 30)
            };
            detailsButton.Click += DetailsButton_Click;

            this.Controls.Add(themeLabel);
            this.Controls.Add(fontSizeLabel);
            this.Controls.Add(notificationsCheckBox);
            this.Controls.Add(detailsButton);
        }

        private void LoadSettings()
        {
            currentSettings = Settings.LoadFromFile(settingsFilePath);
        }

        private void SaveSettings()
        {
            currentSettings.SaveToFile(settingsFilePath);
        }

        private void UpdateUI()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Label label)
                {
                    if (label.Text.StartsWith("Тема:"))
                    {
                        label.Text = $"Тема: {currentSettings.Theme}";
                    }
                    else if (label.Text.StartsWith("Размер шрифта:"))
                    {
                        label.Text = $"Размер шрифта: {currentSettings.FontSize}";
                    }
                }
                else if (control is CheckBox checkBox && checkBox.Text == "Уведомления включены")
                {
                    checkBox.Checked = currentSettings.NotificationsEnabled;
                }
            }
        }

        private void DetailsButton_Click(object sender, EventArgs e)
        {
            var settingsForm = new SettingsForm(currentSettings);
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                currentSettings = settingsForm.UpdatedSettings;
                SaveSettings();
                UpdateUI();
            }
        }
    }
}