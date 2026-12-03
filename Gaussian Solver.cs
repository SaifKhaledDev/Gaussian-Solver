using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace GaussianSolver
{
    public class MainForm : Form
    {
        private readonly Color forest = Color.FromArgb(35, 67, 57);
        private readonly Color green = Color.FromArgb(69, 111, 88);
        private readonly Color copper = Color.FromArgb(177, 105, 65);
        private readonly Color paper = Color.FromArgb(246, 244, 238);
        private readonly Color ink = Color.FromArgb(39, 49, 44);
        private readonly Color muted = Color.FromArgb(111, 120, 113);
        private readonly Color line = Color.FromArgb(222, 218, 207);
        private readonly Color softGreen = Color.FromArgb(233, 241, 234);
        private readonly Color softCopper = Color.FromArgb(249, 239, 229);
        private readonly Color white = Color.White;
        private NumericUpDown rowsNumeric;
        private NumericUpDown varsNumeric;
        private CheckBox rrefCheckBox;
        private TextBox equationsTextBox;
        private Button solveButton;
        private Button clearButton;
        private Button previousButton;
        private Button nextButton;
        private Button finalButton;
        private DataGridView matrixGrid;
        private Label resultLabel;
        private Label resultBadge;
        private Label stepLabel;
        private Label matrixCaption;
        private Label stepCountLabel;
        private ProgressBar stepProgressBar;
        private TableLayoutPanel rootLayout;
        private Gaussian gaussian;
        private MatrixVisualization visualization;
        private int activeVariablesCount;

        public MainForm()
        {
            InitializeForm();
        }

        private void InitializeForm()
        {
            SetLocalizedText(this, "Gaussian Solver");
            ClientSize = new Size(1320, 850);
            MinimumSize = new Size(1120, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = paper;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            AutoScaleMode = AutoScaleMode.Font;

            rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = paper
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(rootLayout);
            BuildTopHeader();
            BuildMainWorkspace();
            visualization = new MatrixVisualization(matrixGrid, stepLabel, TranslateStepDescription, Translate);
            ApplyGridStyling();
            ApplyLanguage();
        }

        private string Translate(string english)
        {
            return english;
        }

        private void SetLocalizedText(Control control, string english)
        {
            control.Text = english;
        }

        private void ApplyLanguage()
        {
            RightToLeft = RightToLeft.No;
            RightToLeftLayout = false;

            if (equationsTextBox != null) equationsTextBox.RightToLeft = RightToLeft.No;
            if (matrixGrid != null) matrixGrid.RightToLeft = RightToLeft.No;
            if (matrixCaption != null) matrixCaption.TextAlign = ContentAlignment.MiddleLeft;
            if (stepLabel != null) stepLabel.TextAlign = ContentAlignment.MiddleLeft;
            if (resultLabel != null) resultLabel.TextAlign = ContentAlignment.MiddleLeft;
            if (stepProgressBar != null) stepProgressBar.RightToLeft = RightToLeft.No;

            if (gaussian == null)
            {
                if (resultLabel != null) resultLabel.Text = Translate("Enter your equations and solve to see the classification, ranks, and values here.");
                if (resultBadge != null) resultBadge.Text = Translate("READY");
                if (stepLabel != null) stepLabel.Text = Translate("Solve a system to follow every row operation.");
                if (matrixCaption != null) matrixCaption.Text = Translate("The matrix appears here after you solve the system.");
                if (stepCountLabel != null) stepCountLabel.Text = Translate("No steps yet");
                if (stepProgressBar != null) stepProgressBar.Value = 0;
            }
            else
            {
                ShowSummary();
                matrixCaption.Text = Translate("The pivot row is green; the row being changed is highlighted in copper.");
                visualization.RefreshLanguage();
            }
            UpdateNavigation();
        }

        private string TranslateStepDescription(string description)
        {
            return description;
        }

        private string LocalizeError(string message)
        {
            return message;
        }

        private void BuildTopHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 82,
                BackColor = forest,
                Padding = new Padding(28, 12, 24, 10)
            };
            rootLayout.Controls.Add(header, 0, 0);

            Label brand = new Label
            {
                Text = "GAUSSIAN SOLVER",
                AutoSize = true,
                Location = new Point(28, 12),
                Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 248, 241)
            };
            SetLocalizedText(brand, "GAUSSIAN SOLVER");
            header.Controls.Add(brand);

            Label subtitle = new Label
            {
                Text = "A clear, step-by-step workspace for linear systems",
                AutoSize = true,
                Location = new Point(30, 45),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(211, 220, 207)
            };
            SetLocalizedText(subtitle, "A clear, step-by-step workspace for linear systems");
            header.Controls.Add(subtitle);

            FlowLayoutPanel presets = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 486,
                Height = 56,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0),
                BackColor = Color.Transparent
            };
            header.Controls.Add(presets);

            Label sampleCaption = new Label
            {
                Text = "TRY AN EXAMPLE",
                AutoSize = true,
                ForeColor = Color.FromArgb(211, 220, 207),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Margin = new Padding(0, 12, 10, 0)
            };
            SetLocalizedText(sampleCaption, "TRY AN EXAMPLE");
            presets.Controls.Add(sampleCaption);
            presets.Controls.Add(CreatePresetButton("Inconsistent", () => LoadPreset(2, 2, "x + y = 4\r\nx + y = 9")));
            presets.Controls.Add(CreatePresetButton("Infinite", () => LoadPreset(2, 2, "x + 2y = 5\r\n2x + 4y = 10")));
            presets.Controls.Add(CreatePresetButton("Unique 3×3", () => LoadPreset(3, 3, "x + 2y + 3z = 9\r\n2x - y + z = 8\r\n3x - z = 3")));
        }

        private Button CreatePresetButton(string title, Action action)
        {
            Button button = new Button
            {
                Text = title,
                Size = new Size(106, 34),
                Margin = new Padding(6, 2, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(53, 89, 73),
                ForeColor = white,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(103, 137, 112);
            button.FlatAppearance.BorderSize = 1;
            SetLocalizedText(button, title);
            button.Click += (sender, args) => action();
            return button;
        }

        private void BuildMainWorkspace()
        {
            TableLayoutPanel workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(22, 20, 22, 20),
                BackColor = paper
            };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(workspace, 0, 1);

            TableLayoutPanel left = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 10, 0),
                BackColor = paper
            };
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            workspace.Controls.Add(left, 0, 0);

            TableLayoutPanel right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(10, 0, 0, 0),
                BackColor = paper
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            workspace.Controls.Add(right, 1, 0);

            BuildInputCard(left);
            BuildSummaryCard(left);
            BuildMatrixCard(right);
            BuildStepsCard(right);
        }

        private Panel CreateCard(TableLayoutPanel parent, int row, string title, string eyebrow)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, row == 0 ? 0 : 9, 0, row == 0 ? 9 : 0),
                BackColor = white,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(card, 0, row);

            Panel titleBar = new Panel { Height = 54, BackColor = Color.FromArgb(248, 247, 242), Padding = new Padding(18, 8, 18, 4) };
            Label titleLabel = new Label
            {
                Text = title,
                AutoSize = true,
                Location = new Point(18, 7),
                Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
                ForeColor = ink
            };
            SetLocalizedText(titleLabel, title);
            Label eyebrowLabel = new Label
            {
                Text = eyebrow.ToUpperInvariant(),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = muted
            };
            SetLocalizedText(eyebrowLabel, eyebrow.ToUpperInvariant());
            titleBar.Controls.Add(titleLabel);
            titleBar.Controls.Add(eyebrowLabel);
            titleBar.Resize += (sender, args) => eyebrowLabel.Location = new Point(titleBar.ClientSize.Width - eyebrowLabel.Width - 18, 14);
            card.Controls.Add(titleBar);
            card.Tag = titleBar;
            return card;
        }

        private Panel CreateCardBody(Panel card, Padding padding)
        {
            Panel titleBar = (Panel)card.Tag;
            Panel body = new Panel { Padding = padding, BackColor = white, Margin = Padding.Empty };
            card.Controls.Add(body);
            EventHandler arrange = (sender, args) =>
            {
                titleBar.Bounds = new Rectangle(0, 0, card.ClientSize.Width, 54);
                body.Bounds = new Rectangle(0, 54, card.ClientSize.Width, Math.Max(0, card.ClientSize.Height - 54));
            };
            card.Resize += arrange;
            arrange(card, EventArgs.Empty);
            titleBar.BringToFront();
            return body;
        }

        private void BuildInputCard(TableLayoutPanel parent)
        {
            Panel card = CreateCard(parent, 0, "Build a system", "INPUT");
            Panel body = CreateCardBody(card, new Padding(18, 12, 18, 16));
            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Margin = Padding.Empty,
                BackColor = white
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            body.Controls.Add(content);

            TableLayoutPanel dimensions = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = white
            };
            dimensions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            dimensions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            dimensions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            dimensions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            dimensions.Controls.Add(CreateFieldLabel("Equations"), 0, 0);
            rowsNumeric = CreateNumberControl(3, 20);
            dimensions.Controls.Add(rowsNumeric, 1, 0);
            dimensions.Controls.Add(CreateFieldLabel("Variables"), 2, 0);
            varsNumeric = CreateNumberControl(3, 10);
            dimensions.Controls.Add(varsNumeric, 3, 0);
            content.Controls.Add(dimensions, 0, 0);

            Panel modePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = Color.FromArgb(248, 247, 242),
                Padding = new Padding(10, 5, 10, 4)
            };
            rrefCheckBox = new CheckBox
            {
                Text = "Show reduced form (RREF)",
                Checked = true,
                AutoSize = true,
                Location = new Point(8, 5),
                ForeColor = ink,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = modePanel.BackColor,
                UseVisualStyleBackColor = false
            };
            SetLocalizedText(rrefCheckBox, "Show reduced form (RREF)");
            rrefCheckBox.FlatAppearance.BorderColor = green;
            rrefCheckBox.FlatAppearance.CheckedBackColor = green;
            rrefCheckBox.FlatAppearance.MouseOverBackColor = softGreen;
            modePanel.Controls.Add(rrefCheckBox);
            Label modeHint = new Label
            {
                Text = "Turn off to show row echelon form (REF).",
                AutoSize = true,
                Location = new Point(28, 29),
                ForeColor = muted,
                Font = new Font("Segoe UI", 8.2F)
            };
            SetLocalizedText(modeHint, "Turn off to show row echelon form (REF).");
            modePanel.Controls.Add(modeHint);
            content.Controls.Add(modePanel, 0, 1);

            Label equationHint = new Label
            {
                Text = "Enter one equation per line. Use x, y, z, w… and a decimal point.",
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = muted,
                Font = new Font("Segoe UI", 8.5F)
            };
            SetLocalizedText(equationHint, "Enter one equation per line. Use x, y, z, w… and a decimal point.");
            content.Controls.Add(equationHint, 0, 2);

            Panel actions = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0), BackColor = white };
            solveButton = CreateActionButton("Solve system", green, white, 150);
            solveButton.Dock = DockStyle.Left;
            solveButton.Click += SolveButton_Click;
            actions.Controls.Add(solveButton);
            clearButton = CreateActionButton("Clear", Color.FromArgb(247, 246, 241), ink, 94);
            clearButton.FlatAppearance.BorderColor = line;
            clearButton.FlatAppearance.BorderSize = 1;
            clearButton.Dock = DockStyle.Right;
            clearButton.Click += ClearButton_Click;
            actions.Controls.Add(clearButton);
            content.Controls.Add(actions, 0, 4);

            equationsTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                AcceptsReturn = true,
                AcceptsTab = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = false,
                Font = new Font("Cascadia Mono", 10.5F),
                BackColor = Color.FromArgb(250, 249, 246),
                ForeColor = ink,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "x + 2y + 3z = 9\r\n2x - y + z = 8\r\n3x - z = 3"
            };
            content.Controls.Add(equationsTextBox, 0, 3);
        }

        private Label CreateFieldLabel(string text)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = muted, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        }

        private NumericUpDown CreateNumberControl(int value, int maximum)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = maximum,
                Value = value,
                TextAlign = HorizontalAlignment.Center,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(250, 249, 246),
                ForeColor = ink,
                Margin = new Padding(3, 8, 14, 8)
            };
        }

        private Button CreateActionButton(string title, Color back, Color fore, int width)
        {
            Button button = new Button
            {
                Text = title,
                Width = width,
                Height = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            SetLocalizedText(button, title);
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void BuildSummaryCard(TableLayoutPanel parent)
        {
            Panel card = CreateCard(parent, 1, "Solution overview", "RESULT");
            Panel body = CreateCardBody(card, new Padding(18, 7, 18, 14));
            TableLayoutPanel content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, BackColor = white };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            body.Controls.Add(content);
            resultBadge = new Label
            {
                Text = "READY",
                AutoSize = true,
                BackColor = softGreen,
                ForeColor = forest,
                Padding = new Padding(9, 4, 9, 4),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleCenter
            };
            SetLocalizedText(resultBadge, "READY");
            content.Controls.Add(resultBadge, 0, 0);
            resultLabel = new Label
            {
                Text = "Enter your equations and solve to see the classification, ranks, and values here.",
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 8, 0, 0),
                ForeColor = ink,
                Font = new Font("Segoe UI", 9.5F),
                AutoEllipsis = true
            };
            SetLocalizedText(resultLabel, "Enter your equations and solve to see the classification, ranks, and values here.");
            content.Controls.Add(resultLabel, 0, 1);
        }

        private void BuildMatrixCard(TableLayoutPanel parent)
        {
            Panel card = CreateCard(parent, 0, "Augmented matrix", "LIVE VIEW");
            Panel body = CreateCardBody(card, new Padding(18, 5, 18, 16));
            TableLayoutPanel content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, BackColor = white };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            body.Controls.Add(content);
            matrixCaption = new Label
            {
                Text = "The matrix appears here after you solve the system.",
                Dock = DockStyle.Fill,
                ForeColor = muted,
                Font = new Font("Segoe UI", 8.5F),
                TextAlign = ContentAlignment.MiddleLeft
            };
            SetLocalizedText(matrixCaption, "The matrix appears here after you solve the system.");
            content.Controls.Add(matrixCaption, 0, 0);
            matrixGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(250, 249, 246),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = true,
                RowHeadersWidth = 58,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                RightToLeft = RightToLeft.No,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 34 },
                EditMode = DataGridViewEditMode.EditProgrammatically
            };
            content.Controls.Add(matrixGrid, 0, 1);
        }

        private void BuildStepsCard(TableLayoutPanel parent)
        {
            Panel card = CreateCard(parent, 1, "Row operations", "STEP BY STEP");
            Panel body = CreateCardBody(card, new Padding(18, 7, 18, 14));
            TableLayoutPanel content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty, BackColor = white };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            body.Controls.Add(content);
            stepCountLabel = new Label
            {
                Text = "No steps yet",
                Dock = DockStyle.Fill,
                Height = 27,
                ForeColor = muted,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            SetLocalizedText(stepCountLabel, "No steps yet");
            content.Controls.Add(stepCountLabel, 0, 0);

            stepProgressBar = new ProgressBar
            {
                Dock = DockStyle.Fill,
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Style = ProgressBarStyle.Continuous,
                ForeColor = green,
                Margin = new Padding(0, 2, 0, 2)
            };
            content.Controls.Add(stepProgressBar, 0, 1);

            Panel description = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 247, 242),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(14)
            };
            content.Controls.Add(description, 0, 2);
            stepLabel = new Label
            {
                Text = "Solve a system to follow every row operation.",
                Dock = DockStyle.Fill,
                ForeColor = ink,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };
            SetLocalizedText(stepLabel, "Solve a system to follow every row operation.");
            description.Controls.Add(stepLabel);

            TableLayoutPanel navigation = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 9, 0, 0)
            };
            navigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            navigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            navigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            previousButton = CreateActionButton("‹  Previous", Color.FromArgb(247, 246, 241), ink, 100);
            nextButton = CreateActionButton("Next  ›", green, white, 100);
            finalButton = CreateActionButton("Show final matrix", copper, white, 140);
            previousButton.Dock = DockStyle.Fill;
            nextButton.Dock = DockStyle.Fill;
            finalButton.Dock = DockStyle.Fill;
            previousButton.Margin = new Padding(0, 0, 5, 0);
            nextButton.Margin = new Padding(5, 0, 5, 0);
            finalButton.Margin = new Padding(5, 0, 0, 0);
            previousButton.Enabled = false;
            nextButton.Enabled = false;
            finalButton.Enabled = false;
            previousButton.Click += PreviousButton_Click;
            nextButton.Click += NextButton_Click;
            finalButton.Click += FinalButton_Click;
            navigation.Controls.Add(previousButton, 0, 0);
            navigation.Controls.Add(nextButton, 1, 0);
            navigation.Controls.Add(finalButton, 2, 0);
            content.Controls.Add(navigation, 0, 3);
        }

        private void ApplyGridStyling()
        {
            matrixGrid.EnableHeadersVisualStyles = false;
            matrixGrid.ColumnHeadersDefaultCellStyle.BackColor = forest;
            matrixGrid.ColumnHeadersDefaultCellStyle.ForeColor = white;
            matrixGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            matrixGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            matrixGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            matrixGrid.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 237, 229);
            matrixGrid.RowHeadersDefaultCellStyle.ForeColor = muted;
            matrixGrid.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            matrixGrid.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            matrixGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            matrixGrid.DefaultCellStyle.Font = new Font("Cascadia Mono", 10F);
            matrixGrid.DefaultCellStyle.ForeColor = ink;
            matrixGrid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            matrixGrid.DefaultCellStyle.SelectionBackColor = softGreen;
            matrixGrid.DefaultCellStyle.SelectionForeColor = ink;
            matrixGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 246, 241);
            matrixGrid.GridColor = line;
            matrixGrid.RowTemplate.Height = 34;
        }

        private void LoadPreset(int equationCount, int variableCount, string equations)
        {
            rowsNumeric.Value = equationCount;
            varsNumeric.Value = variableCount;
            equationsTextBox.Text = equations;
            ResetOutput();
        }

        private void SolveButton_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = (int)rowsNumeric.Value;
                int variables = (int)varsNumeric.Value;
                string[] equations = Array.FindAll(
                    equationsTextBox.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries),
                    lineText => !string.IsNullOrWhiteSpace(lineText));

                if (equations.Length != rows)
                    throw new FormatException("You selected " + rows + " equations, but entered " + equations.Length + " non-empty lines.");

                Matrix matrix = new Matrix(rows, variables + 1);
                for (int row = 0; row < rows; row++)
                {
                    try
                    {
                        double[] parsed = EquationParser.ParseEquation(equations[row].Trim(), variables);
                        for (int col = 0; col <= variables; col++) matrix.SetValue(row, col, parsed[col]);
                    }
                    catch (FormatException ex)
                    {
                        throw new FormatException("Equation " + (row + 1) + ": " + ex.Message);
                    }
                }

                Gaussian nextGaussian = new Gaussian();
                nextGaussian.Solve(matrix, variables, rrefCheckBox.Checked);
                activeVariablesCount = variables;
                gaussian = nextGaussian;
                visualization.LoadSteps(gaussian);
                UpdateNavigation();
                finalButton.Enabled = true;
                matrixCaption.Text = Translate("The pivot row is green; the row being changed is highlighted in copper.");
                ShowSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, LocalizeError(ex.Message), Translate("Check the system"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowSummary()
        {
            string type;
            switch (gaussian.ResultType)
            {
                case SolutionType.Unique: type = Translate("Unique solution"); break;
                case SolutionType.Infinite: type = Translate("Infinitely many solutions"); break;
                default: type = Translate("No solution"); break;
            }
            resultBadge.Text = type.ToUpperInvariant();
            resultBadge.BackColor = gaussian.ResultType == SolutionType.NoSolution ? softCopper : softGreen;
            resultBadge.ForeColor = gaussian.ResultType == SolutionType.NoSolution ? copper : forest;

            string summary = Translate("Coefficient rank: ") + gaussian.Rank + "\r\n" +
                             Translate("Augmented rank: ") + gaussian.AugmentedRank + "\r\n" +
                             Translate("Recorded states: ") + gaussian.Steps.Count;
            if (gaussian.ResultType == SolutionType.Unique)
            {
                summary += "\r\n\r\n";
                for (int index = 0; index < activeVariablesCount; index++)
                    summary += EquationParser.GetVariableName(index) + " = " + gaussian.SolutionValues[index].ToString("0.####", CultureInfo.InvariantCulture) + "\r\n";
            }
            else if (gaussian.ResultType == SolutionType.Infinite)
            {
                summary += "\r\n\r\n" + Translate("At least one variable is free, so the system has infinitely many solutions.");
            }
            else
            {
                summary += "\r\n\r\n" + Translate("A zero-coefficient row has a non-zero result, so the system is inconsistent.");
            }
            resultLabel.Text = summary.TrimEnd();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            equationsTextBox.Clear();
            ResetOutput();
        }

        private void ResetOutput()
        {
            gaussian = null;
            activeVariablesCount = 0;
            if (visualization != null) visualization.ClearDisplay();
            if (resultLabel != null) resultLabel.Text = Translate("Enter your equations and solve to see the classification, ranks, and values here.");
            if (resultBadge != null)
            {
                resultBadge.Text = Translate("READY");
                resultBadge.BackColor = softGreen;
                resultBadge.ForeColor = forest;
            }
            if (stepLabel != null) stepLabel.Text = Translate("Solve a system to follow every row operation.");
            if (matrixCaption != null) matrixCaption.Text = Translate("The matrix appears here after you solve the system.");
            if (stepCountLabel != null) stepCountLabel.Text = Translate("No steps yet");
            if (stepProgressBar != null) stepProgressBar.Value = 0;
            UpdateNavigation();
            if (finalButton != null) finalButton.Enabled = false;
        }

        private void PreviousButton_Click(object sender, EventArgs e)
        {
            if (gaussian == null) return;
            visualization.PreviousStep();
            UpdateNavigation();
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (gaussian == null) return;
            visualization.NextStep();
            UpdateNavigation();
        }

        private void FinalButton_Click(object sender, EventArgs e)
        {
            if (gaussian == null) return;
            visualization.DisplayFinalResult();
            UpdateNavigation();
        }

        private void UpdateNavigation()
        {
            if (visualization == null) return;
            previousButton.Enabled = visualization.CanGoPrevious;
            nextButton.Enabled = visualization.CanGoNext;
            int stepNumber = visualization.CurrentStepNumber;
            int totalSteps = visualization.TotalSteps;
            int progress = totalSteps == 0 ? 0 : (int)Math.Round(stepNumber * 100.0 / totalSteps);
            stepProgressBar.Value = Math.Max(stepProgressBar.Minimum, Math.Min(stepProgressBar.Maximum, progress));
            stepCountLabel.Text = totalSteps == 0
                ? "No steps yet"
                : "STEP " + stepNumber + " / " + totalSteps + " · " + progress + "%";
        }
    }
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public enum SolutionType
    {
        Unique,
        Infinite,
        NoSolution
    }

    public sealed class Matrix
    {
        private readonly double[,] values;
        public int Rows { get; }
        public int Columns { get; }

        public Matrix(int rows, int columns)
        {
            if (rows < 1 || columns < 2) throw new ArgumentOutOfRangeException("Matrix dimensions are invalid.");
            Rows = rows;
            Columns = columns;
            values = new double[rows, columns];
        }

        public double GetValue(int row, int column) => values[row, column];
        public void SetValue(int row, int column, double value) => values[row, column] = value;

        public Matrix Clone()
        {
            Matrix copy = new Matrix(Rows, Columns);
            Array.Copy(values, copy.values, values.Length);
            return copy;
        }
    }

    public sealed class GaussianStep
    {
        public string Description { get; }
        public Matrix State { get; }
        public int[] AffectedRows { get; }
        public GaussianStep(string description, Matrix state, params int[] affectedRows)
        {
            Description = description;
            State = state.Clone();
            AffectedRows = (int[])affectedRows.Clone();
        }
    }

    public sealed class Gaussian
    {
        private const double Epsilon = 1e-10;
        public List<GaussianStep> Steps { get; } = new List<GaussianStep>();
        public Matrix ResultMatrix { get; private set; }
        public int Rank { get; private set; }
        public int AugmentedRank { get; private set; }
        public double[] SolutionValues { get; private set; }
        public SolutionType ResultType { get; private set; }

        public void Solve(Matrix input, int variables, bool reduced)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (variables < 1 || input.Columns != variables + 1) throw new ArgumentException("The matrix dimensions do not match the variable count.");
            Steps.Clear();
            Matrix work = input.Clone();
            Steps.Add(new GaussianStep("Initial augmented matrix", work));
            int pivotRow = 0;

            for (int col = 0; col < variables && pivotRow < work.Rows; col++)
            {
                int best = pivotRow;
                for (int row = pivotRow + 1; row < work.Rows; row++)
                    if (Math.Abs(work.GetValue(row, col)) > Math.Abs(work.GetValue(best, col))) best = row;
                if (Math.Abs(work.GetValue(best, col)) <= Epsilon) continue;

                if (best != pivotRow)
                {
                    SwapRows(work, best, pivotRow);
                    Steps.Add(new GaussianStep("Swap R" + (pivotRow + 1) + " and R" + (best + 1) + " to move the strongest pivot into place.", work, pivotRow, best));
                }

                double pivot = work.GetValue(pivotRow, col);
                if (reduced && Math.Abs(pivot - 1.0) > Epsilon)
                {
                    ScaleRow(work, pivotRow, 1.0 / pivot);
                    Steps.Add(new GaussianStep("Divide R" + (pivotRow + 1) + " by " + Format(pivot) + " to make the pivot equal to 1.", work, pivotRow));
                }

                int firstRow = reduced ? 0 : pivotRow + 1;
                int lastRow = reduced ? work.Rows : work.Rows;
                for (int row = firstRow; row < lastRow; row++)
                {
                    if (row == pivotRow) continue;
                    double factor = work.GetValue(row, col) / work.GetValue(pivotRow, col);
                    if (Math.Abs(factor) <= Epsilon) continue;
                    AddRowMultiple(work, row, pivotRow, -factor);
                    Steps.Add(new GaussianStep("R" + (row + 1) + " ← R" + (row + 1) + " - (" + Format(factor) + ")R" + (pivotRow + 1) + " to clear the entry in the pivot column.", work, pivotRow, row));
                }
                pivotRow++;
            }

            Rank = pivotRow;
            AugmentedRank = 0;
            for (int row = 0; row < work.Rows; row++)
            {
                bool hasAugmentedValue = false;
                for (int col = 0; col < work.Columns; col++)
                    if (Math.Abs(work.GetValue(row, col)) > Epsilon) { hasAugmentedValue = true; break; }
                if (hasAugmentedValue) AugmentedRank++;
            }
            ResultMatrix = work.Clone();
            bool inconsistent = false;
            for (int row = 0; row < work.Rows; row++)
            {
                bool allZero = true;
                for (int col = 0; col < variables; col++)
                    if (Math.Abs(work.GetValue(row, col)) > Epsilon) { allZero = false; break; }
                if (allZero && Math.Abs(work.GetValue(row, variables)) > Epsilon) { inconsistent = true; break; }
            }
            ResultType = inconsistent ? SolutionType.NoSolution : (Rank == variables ? SolutionType.Unique : SolutionType.Infinite);
            SolutionValues = new double[variables];
            if (ResultType == SolutionType.Unique)
            {
                for (int row = variables - 1; row >= 0; row--)
                {
                    double value = work.GetValue(row, variables);
                    for (int col = row + 1; col < variables; col++) value -= work.GetValue(row, col) * SolutionValues[col];
                    SolutionValues[row] = value / work.GetValue(row, row);
                }
            }
        }

        private static void SwapRows(Matrix m, int a, int b)
        {
            for (int col = 0; col < m.Columns; col++)
            {
                double temp = m.GetValue(a, col);
                m.SetValue(a, col, m.GetValue(b, col));
                m.SetValue(b, col, temp);
            }
        }
        private static void ScaleRow(Matrix m, int row, double factor)
        {
            for (int col = 0; col < m.Columns; col++) m.SetValue(row, col, m.GetValue(row, col) * factor);
        }
        private static void AddRowMultiple(Matrix m, int target, int source, double factor)
        {
            for (int col = 0; col < m.Columns; col++)
            {
                double value = m.GetValue(target, col) + factor * m.GetValue(source, col);
                m.SetValue(target, col, Math.Abs(value) < Epsilon ? 0 : value);
            }
        }
        private static string Format(double value) => value.ToString("0.####", CultureInfo.InvariantCulture);
    }

    public sealed class MatrixVisualization
    {
        private readonly DataGridView grid;
        private readonly Label stepLabel;
        private readonly Func<string, string> descriptionTranslator;
        private readonly Func<string, string> textTranslator;
        private readonly List<GaussianStep> steps = new List<GaussianStep>();
        private int currentIndex;

        public bool CanGoPrevious => steps.Count > 0 && currentIndex > 0;
        public bool CanGoNext => steps.Count > 0 && currentIndex < steps.Count - 1;
        public int CurrentStepNumber => steps.Count == 0 ? 0 : currentIndex + 1;
        public int TotalSteps => steps.Count;

        public MatrixVisualization(DataGridView grid, Label stepLabel, Func<string, string> descriptionTranslator, Func<string, string> textTranslator)
        {
            this.grid = grid ?? throw new ArgumentNullException(nameof(grid));
            this.stepLabel = stepLabel ?? throw new ArgumentNullException(nameof(stepLabel));
            this.descriptionTranslator = descriptionTranslator ?? throw new ArgumentNullException(nameof(descriptionTranslator));
            this.textTranslator = textTranslator ?? throw new ArgumentNullException(nameof(textTranslator));
        }

        public void LoadSteps(Gaussian gaussian)
        {
            steps.Clear();
            steps.AddRange(gaussian.Steps);
            currentIndex = 0;
            DisplayCurrent();
        }
        public void PreviousStep() { if (CanGoPrevious) { currentIndex--; DisplayCurrent(); } }
        public void NextStep() { if (CanGoNext) { currentIndex++; DisplayCurrent(); } }
        public void DisplayFinalResult() { if (steps.Count > 0) { currentIndex = steps.Count - 1; DisplayCurrent(); } }
        public void RefreshLanguage() { if (steps.Count > 0) DisplayCurrent(); }

        public void ClearDisplay()
        {
            steps.Clear();
            currentIndex = 0;
            grid.Columns.Clear();
            grid.Rows.Clear();
        }

        private void DisplayCurrent()
        {
            if (steps.Count == 0) return;
            GaussianStep step = steps[currentIndex];
            Matrix matrix = step.State;
            grid.SuspendLayout();
            grid.Columns.Clear();
            grid.Rows.Clear();
            for (int col = 0; col < matrix.Columns - 1; col++)
            {
                string name = EquationParser.GetVariableName(col);
                grid.Columns.Add("c" + col, name);
            }
            grid.Columns.Add("rhs", textTranslator("Result"));
            foreach (DataGridViewColumn column in grid.Columns) column.SortMode = DataGridViewColumnSortMode.NotSortable;
            for (int row = 0; row < matrix.Rows; row++)
            {
                int index = grid.Rows.Add();
                grid.Rows[index].HeaderCell.Value = "R" + (row + 1);
                for (int col = 0; col < matrix.Columns; col++)
                    grid.Rows[index].Cells[col].Value = matrix.GetValue(row, col).ToString("0.####", CultureInfo.InvariantCulture);
                if (Array.IndexOf(step.AffectedRows, row) == 0)
                    grid.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(233, 241, 234);
                else if (Array.IndexOf(step.AffectedRows, row) > 0)
                    grid.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(249, 239, 229);
            }
            if (matrix.Columns > 1) grid.Columns[matrix.Columns - 2].DividerWidth = 2;
            grid.ClearSelection();
            stepLabel.Text = descriptionTranslator(step.Description);
            grid.ResumeLayout();
        }
    }

    public static class EquationParser
    {
        private static readonly string[] Names = { "x", "y", "z", "w", "v", "u", "t", "s", "r", "q" };
        private static readonly System.Text.RegularExpressions.Regex TermRegex = new System.Text.RegularExpressions.Regex(
            @"([+-]?)(?:(\d+(?:\.\d*)?|\.\d+)?([a-zA-Z][a-zA-Z0-9]*)|(\d+(?:\.\d*)?|\.\d+))",
            System.Text.RegularExpressions.RegexOptions.Compiled);

        public static string GetVariableName(int index) => index >= 0 && index < Names.Length ? Names[index] : "x" + (index + 1);

        public static double[] ParseEquation(string equation, int variables)
        {
            if (string.IsNullOrWhiteSpace(equation)) throw new FormatException("An equation line is empty.");
            string[] sides = equation.Split('=');
            if (sides.Length != 2) throw new FormatException("Each line must contain exactly one '=' sign: " + equation);
            double[] result = new double[variables + 1];
            ParseExpression(sides[0], result, variables, 1.0);
            ParseExpression(sides[1], result, variables, -1.0);
            result[variables] = -result[variables];
            return result;
        }

        private static void ParseExpression(string expression, double[] result, int variables, double sideSign)
        {
            string compact = System.Text.RegularExpressions.Regex.Replace(expression, @"\s+", "");
            if (compact.Length == 0) throw new FormatException("Both sides of the equation need a value.");
            int position = 0;
            foreach (System.Text.RegularExpressions.Match match in TermRegex.Matches(compact))
            {
                if (match.Index != position) throw new FormatException("Cannot understand this part of the equation: " + compact.Substring(position));
                position += match.Length;
                double sign = match.Groups[1].Value == "-" ? -1.0 : 1.0;
                string variable = match.Groups[3].Value;
                if (variable.Length > 0)
                {
                    double coefficient = match.Groups[2].Value.Length == 0 ? 1.0 : ParseNumber(match.Groups[2].Value);
                    int index = Array.FindIndex(Names, n => string.Equals(n, variable, StringComparison.OrdinalIgnoreCase));
                    if (index < 0 || index >= variables)
                        throw new FormatException("Unknown variable '" + variable + "'. Use " + string.Join(", ", Names, 0, variables) + ".");
                    result[index] += sideSign * sign * coefficient;
                }
                else
                {
                    result[variables] += sideSign * sign * ParseNumber(match.Groups[4].Value);
                }
            }
            if (position != compact.Length) throw new FormatException("Cannot understand this part of the equation: " + compact.Substring(position));
        }

        private static double ParseNumber(string text)
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || double.IsNaN(value) || double.IsInfinity(value))
                throw new FormatException("Invalid number: " + text);
            return value;
        }
    }
}






