using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormsDemo
{
    public partial class SettingsForm : Form
    {
        public Settings UpdatedSettings { get; private set; }

        public SettingsForm(Settings currentSettings)
        {
            InitializeComponent();
            UpdatedSettings = currentSettings;
            LoadCurrentSettings();
        }

        private void InitializeComponent()
        {
            this.Text = "Детальные настройки";
            this.Size = new Size(450, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Тема
            var themeLabel = new Label
            {
                Text = "Тема:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            var themeComboBox = new ComboBox
            {
                Location = new Point(150, 20),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            themeComboBox.Items.AddRange(new object[] { "Light", "Dark", "Blue", "Green" });

            // Размер шрифта
            var fontSizeLabel = new Label
            {
                Text = "Размер шрифта:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            var fontSizeNumeric = new NumericUpDown
            {
                Location = new Point(150, 60),
                Width = 100,
                Minimum = 8,
                Maximum = 24,
                Value = 12
            };

            // Уведомления
            var notificationsCheckBox = new CheckBox
            {
                Text = "Включить уведомления",
                Location = new Point(20, 100),
                AutoSize = true
            };

            // Язык
            var languageLabel = new Label
            {
                Text = "Язык:",
                Location = new Point(20, 140),
                AutoSize = true
            };

            var languageComboBox = new ComboBox
            {
                Location = new Point(150, 140),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            languageComboBox.Items.AddRange(new object[] { "English", "Russian", "French", "German" });

            // Автосохранение
            var autoSaveCheckBox = new CheckBox
            {
                Text = "Автосохранение",
                Location = new Point(20, 180),
                AutoSize = true
            };

            var intervalLabel = new Label
            {
                Text = "Интервал (мин):",
                Location = new Point(20, 220),
                AutoSize = true
            };

            var intervalNumeric = new NumericUpDown
            {
                Location = new Point(150, 220),
                Width = 100,
                Minimum = 1,
                Maximum = 60,
                Value = 10
            };

            // Кнопки
            var okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(250, 270),
                Size = new Size(80, 30)
            };

            var cancelButton = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Location = new Point(150, 270),
                Size = new Size(80, 30)
            };

            // Привязка событий
            themeComboBox.SelectedIndexChanged += (s, e) => UpdatedSettings.Theme = themeComboBox.Text;
            fontSizeNumeric.ValueChanged += (s, e) => UpdatedSettings.FontSize = (int)fontSizeNumeric.Value;
            notificationsCheckBox.CheckedChanged += (s, e) => UpdatedSettings.NotificationsEnabled = notificationsCheckBox.Checked;
            languageComboBox.SelectedIndexChanged += (s, e) => UpdatedSettings.Language = languageComboBox.Text;
            autoSaveCheckBox.CheckedChanged += (s, e) => UpdatedSettings.AutoSave = autoSaveCheckBox.Checked;
            intervalNumeric.ValueChanged += (s, e) => UpdatedSettings.AutoSaveInterval = (int)intervalNumeric.Value;

            this.Controls.Add(themeLabel);
            this.Controls.Add(themeComboBox);
            this.Controls.Add(fontSizeLabel);
            this.Controls.Add(fontSizeNumeric);
            this.Controls.Add(notificationsCheckBox);
            this.Controls.Add(languageLabel);
            this.Controls.Add(languageComboBox);
            this.Controls.Add(autoSaveCheckBox);
            this.Controls.Add(intervalLabel);
            this.Controls.Add(intervalNumeric);
            this.Controls.Add(okButton);
            this.Controls.Add(cancelButton);

            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }

        private void LoadCurrentSettings()
        {
            foreach (Control control in this.Controls)
            {
                if (control is ComboBox comboBox && comboBox.Location.Y == 20) // Тема
                {
                    comboBox.Text = UpdatedSettings.Theme;
                }
                else if (control is NumericUpDown numeric && numeric.Location.Y == 60) // Размер шрифта
                {
                    numeric.Value = UpdatedSettings.FontSize;
                }
                else if (control is CheckBox checkBox && checkBox.Location.Y == 100) // Уведомления
                {
                    checkBox.Checked = UpdatedSettings.NotificationsEnabled;
                }
                else if (control is ComboBox langComboBox && langComboBox.Location.Y == 140) // Язык
                {
                    langComboBox.Text = UpdatedSettings.Language;
                }
                else if (control is CheckBox autoSaveCheckBox && autoSaveCheckBox.Location.Y == 180) // Автосохранение
                {
                    autoSaveCheckBox.Checked = UpdatedSettings.AutoSave;
                }
                else if (control is NumericUpDown intervalNumeric && intervalNumeric.Location.Y == 220) // Интервал
                {
                    intervalNumeric.Value = UpdatedSettings.AutoSaveInterval;
                }
            }
        }
    }
}
