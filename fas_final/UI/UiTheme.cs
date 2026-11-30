using System;
using System.Drawing;
using System.Windows.Forms;

namespace fas_final.UI
{
    public static class UiTheme
    {
        public static readonly Color PrimaryNavy = Color.FromArgb(26, 74, 122);
        public static readonly Color SidebarBg = Color.FromArgb(20, 70, 107);
        public static readonly Color SidebarButtonHover = Color.FromArgb(32, 95, 142);
        public static readonly Color SidebarButtonActive = Color.FromArgb(41, 128, 185);
        public static readonly Color ContentBg = Color.FromArgb(245, 247, 250);
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(218, 224, 233);
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color SuccessGreen = Color.FromArgb(16, 149, 93);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color AltRowBg = Color.FromArgb(248, 250, 252);
        public static readonly Color SelectionBg = Color.FromArgb(219, 234, 254);
        public static readonly Color SelectionFg = Color.FromArgb(30, 58, 138);

        public static void ApplyGridStyle(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 32;
            grid.RowTemplate.Height = 28;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ScrollBars = ScrollBars.Both;

            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryNavy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = SelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = SelectionFg;
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

            grid.AlternatingRowsDefaultCellStyle.BackColor = AltRowBg;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = SelectionBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = SelectionFg;

            grid.DataBindingComplete += (s, e) =>
            {
                EnsureReadableColumnWidths(grid);
            };
        }

        public static void EnsureReadableColumnWidths(DataGridView grid)
        {
            if (grid == null) return;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ScrollBars = ScrollBars.Both;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                string name = (col.Name ?? string.Empty).ToLowerInvariant();
                string header = (col.HeaderText ?? string.Empty).ToLowerInvariant();

                int calculatedWidth = 130;

                if (name.Contains("id") || header.Contains("id") || name.Contains("code") || header.Contains("code"))
                {
                    calculatedWidth = 110;
                }
                else if (name.Contains("date") || header.Contains("date") || name.Contains("time") || header.Contains("time") || name.Contains("createdat") || name.Contains("sentat"))
                {
                    calculatedWidth = 160;
                }
                else if (name.Contains("email") || header.Contains("email"))
                {
                    calculatedWidth = 220;
                }
                else if (name.Contains("name") || header.Contains("name") || name.Contains("customer") || header.Contains("customer") || name.Contains("technician") || header.Contains("technician"))
                {
                    calculatedWidth = 180;
                }
                else if (name.Contains("phone") || header.Contains("phone") || name.Contains("contact") || header.Contains("contact"))
                {
                    calculatedWidth = 140;
                }
                else if (name.Contains("address") || header.Contains("address"))
                {
                    calculatedWidth = 240;
                }
                else if (name.Contains("amount") || header.Contains("amount") || name.Contains("price") || header.Contains("price") || header.Contains("tax") || header.Contains("total") || header.Contains("cost"))
                {
                    calculatedWidth = 130;
                }
                else if (name.Contains("status") || header.Contains("status") || name.Contains("tier") || header.Contains("tier") || name.Contains("channel") || header.Contains("role"))
                {
                    calculatedWidth = 120;
                }
                else if (name.Contains("message") || header.Contains("message") || name.Contains("concern") || header.Contains("concern") || name.Contains("desc") || header.Contains("desc") || name.Contains("action") || header.Contains("notes") || header.Contains("log"))
                {
                    calculatedWidth = 320;
                }
                else
                {
                    int headerWidth = (col.HeaderText ?? string.Empty).Length * 11 + 35;
                    calculatedWidth = Math.Max(120, headerWidth);
                }

                col.Width = calculatedWidth;
                col.MinimumWidth = 80;
            }
        }

        public static Button CreatePrimaryButton(string text, int width = 100, int height = 30)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                BackColor = AccentBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Button CreateSuccessButton(string text, int width = 100, int height = 30)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                BackColor = SuccessGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Button CreateDangerButton(string text, int width = 100, int height = 30)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                BackColor = DangerRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Button CreateSecondaryButton(string text, int width = 100, int height = 30)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }

        public static Panel CreateCardPanel()
        {
            return new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12)
            };
        }

        public static string ShowPrompt(string prompt, string title, string defaultValue = "")
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.ClientSize = new Size(420, 160);
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.BackColor = Color.White;

                var lbl = new Label
                {
                    Text = prompt,
                    Location = new Point(20, 15),
                    Size = new Size(380, 40),
                    Font = new Font("Segoe UI", 9F)
                };

                var txt = new TextBox
                {
                    Text = defaultValue,
                    Location = new Point(20, 60),
                    Size = new Size(380, 25),
                    Font = new Font("Segoe UI", 9.5F)
                };

                var btnOk = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new Point(220, 105),
                    Size = new Size(85, 30),
                    BackColor = PrimaryNavy,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                btnOk.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(315, 105),
                    Size = new Size(85, 30),
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = Color.FromArgb(51, 65, 85),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F)
                };
                btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

                form.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                return form.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }

        public static bool ExportDataGridViewToCsv(DataGridView grid, string defaultFileName)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("There are no records to export.", "Export to CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                sfd.FileName = string.IsNullOrWhiteSpace(defaultFileName) ? "FAS_CRM_Export.csv" : defaultFileName;
                sfd.Title = "Export Data to CSV";

                if (sfd.ShowDialog() != DialogResult.OK) return false;

                try
                {
                    var visibleCols = new System.Collections.Generic.List<DataGridViewColumn>();
                    foreach (DataGridViewColumn col in grid.Columns)
                    {
                        if (col.Visible) visibleCols.Add(col);
                    }

                    var sb = new System.Text.StringBuilder();
                    // Header row
                    for (int i = 0; i < visibleCols.Count; i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append(EscapeCsvField(visibleCols[i].HeaderText));
                    }
                    sb.AppendLine();

                    // Data rows
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        for (int i = 0; i < visibleCols.Count; i++)
                        {
                            if (i > 0) sb.Append(",");
                            var val = row.Cells[visibleCols[i].Index].Value;
                            string text = (val == null || val == DBNull.Value) ? string.Empty : Convert.ToString(val);
                            sb.Append(EscapeCsvField(text));
                        }
                        sb.AppendLine();
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), new System.Text.UTF8Encoding(true));
                    MessageBox.Show("Exported " + grid.Rows.Count + " row(s) successfully to:\n" + sfd.FileName, "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        private static string EscapeCsvField(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            bool needsQuotes = value.Contains(",") || value.Contains("\"") || value.Contains("\r") || value.Contains("\n");
            if (!needsQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
