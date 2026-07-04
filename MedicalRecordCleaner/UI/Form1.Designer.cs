namespace MedicalRecordCleaner.UI;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    // Controls
    private Label lblInputFolder;
    private TextBox txtInputFolder;
    private Button btnBrowseInput;
    private Label lblOutputFolder;
    private TextBox txtOutputFolder;
    private Button btnBrowseOutput;
    private GroupBox grpFolders;
    private Button btnProcess;
    private Button btnCancel;
    private ProgressBar progressBar;
    private Label lblStatus;
    private Label lblCurrentFile;
    private Panel pnlStats;
    private Label lblTotalCount;
    private Label lblSuccessCount;
    private Label lblFailCount;
    private GroupBox grpLog;
    private RichTextBox rtbLog;
    private Label lblLog;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        const int pad    = 14;    // outer margin
        const int gap    = 10;    // inner gap
        const int btnW   = 100;   // browse button width
        const int btnH   = 32;
        const int rowH   = 46;    // vertical step between folder rows
        const int fW     = 1100;  // initial client width

        // ═══════════════════════════════════════════════════════════════════════
        // GroupBox: Cấu hình thư mục
        // ═══════════════════════════════════════════════════════════════════════
        grpFolders = new GroupBox
        {
            Text      = "  Cấu hình thư mục  ",
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Location  = new Point(pad, pad),
            Size      = new Size(fW - pad * 2, rowH * 2 + 30),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            Padding   = new Padding(gap, gap + 4, gap, gap),
        };

        // Row 1 – Input folder
        int grpInnerW = fW - pad * 2 - gap * 2 - 2;   // usable width inside group
        int txtW      = grpInnerW - 140 - gap - btnW - gap; // label=140, gap, txt, gap, btn

        lblInputFolder = new Label
        {
            Text      = "📁 Folder nguồn:",
            Location  = new Point(gap, 30),
            Size      = new Size(140, 28),
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };

        txtInputFolder = new TextBox
        {
            Name     = nameof(txtInputFolder),
            Location = new Point(gap + 140 + gap, 30),
            Size     = new Size(txtW, 28),
            ReadOnly = true,
            Font     = new Font("Segoe UI", 10.5f),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        btnBrowseInput = new Button
        {
            Name     = nameof(btnBrowseInput),
            Text     = "Duyệt...",
            Location = new Point(gap + 140 + gap + txtW + gap, 28),
            Size     = new Size(btnW, btnH),
            Font     = new Font("Segoe UI", 10f),
            Anchor   = AnchorStyles.Top | AnchorStyles.Right,
        };
        btnBrowseInput.Click += btnBrowseInput_Click;

        // Row 2 – Output folder
        lblOutputFolder = new Label
        {
            Text      = "📁 Folder kết quả:",
            Location  = new Point(gap, 30 + rowH),
            Size      = new Size(140, 28),
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };

        txtOutputFolder = new TextBox
        {
            Name     = nameof(txtOutputFolder),
            Location = new Point(gap + 140 + gap, 30 + rowH),
            Size     = new Size(txtW, 28),
            ReadOnly = true,
            Font     = new Font("Segoe UI", 10.5f),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        btnBrowseOutput = new Button
        {
            Name     = nameof(btnBrowseOutput),
            Text     = "Duyệt...",
            Location = new Point(gap + 140 + gap + txtW + gap, 28 + rowH),
            Size     = new Size(btnW, btnH),
            Font     = new Font("Segoe UI", 10f),
            Anchor   = AnchorStyles.Top | AnchorStyles.Right,
        };
        btnBrowseOutput.Click += btnBrowseOutput_Click;

        grpFolders.Controls.AddRange(new Control[]
        {
            lblInputFolder,  txtInputFolder,  btnBrowseInput,
            lblOutputFolder, txtOutputFolder, btnBrowseOutput,
        });

        // ═══════════════════════════════════════════════════════════════════════
        // Buttons row
        // ═══════════════════════════════════════════════════════════════════════
        int btnRowY = pad + grpFolders.Height + gap;

        btnProcess = new Button
        {
            Name      = nameof(btnProcess),
            Text      = "▶  Làm sạch dữ liệu",
            Location  = new Point(pad, btnRowY),
            Size      = new Size(220, 46),
            Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 120, 212),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };
        btnProcess.FlatAppearance.BorderSize = 0;
        btnProcess.Click += btnProcess_Click;

        btnCancel = new Button
        {
            Name      = nameof(btnCancel),
            Text      = "⛔  Hủy",
            Location  = new Point(pad + 230, btnRowY),
            Size      = new Size(130, 46),
            Font      = new Font("Segoe UI", 12f),
            Enabled   = false,
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };
        btnCancel.Click += btnCancel_Click;

        // ═══════════════════════════════════════════════════════════════════════
        // Progress + status bar
        // ═══════════════════════════════════════════════════════════════════════
        int progY = btnRowY + 56;

        progressBar = new ProgressBar
        {
            Name     = nameof(progressBar),
            Location = new Point(pad, progY),
            Size     = new Size(fW - pad * 2, 26),
            Style    = ProgressBarStyle.Continuous,
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        lblCurrentFile = new Label
        {
            Name      = nameof(lblCurrentFile),
            Text      = "",
            Location  = new Point(pad, progY + 32),
            Size      = new Size(fW - pad * 2, 24),
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 10f, FontStyle.Italic),
            ForeColor = Color.DimGray,
            Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        // Stats panel
        int statsY = progY + 62;
        pnlStats = new Panel
        {
            Location    = new Point(pad, statsY),
            Size        = new Size(fW - pad * 2, 36),
            BorderStyle = BorderStyle.None,
            Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };

        lblStatus = new Label
        {
            Name      = nameof(lblStatus),
            Text      = "⏳ Sẵn sàng",
            Location  = new Point(0, 6),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };

        lblTotalCount = new Label
        {
            Name      = nameof(lblTotalCount),
            Text      = "Tổng: 0",
            Location  = new Point(340, 6),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 11f),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };

        lblSuccessCount = new Label
        {
            Name      = nameof(lblSuccessCount),
            Text      = "✔ Thành công: 0",
            Location  = new Point(530, 6),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 11f),
            ForeColor = Color.Green,
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };

        lblFailCount = new Label
        {
            Name      = nameof(lblFailCount),
            Text      = "✖ Lỗi: 0",
            Location  = new Point(760, 6),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 11f),
            ForeColor = Color.Firebrick,
            Anchor    = AnchorStyles.Top | AnchorStyles.Left,
        };

        pnlStats.Controls.AddRange(new Control[]
        {
            lblStatus, lblTotalCount, lblSuccessCount, lblFailCount,
        });

        // ═══════════════════════════════════════════════════════════════════════
        // GroupBox: Log
        // ═══════════════════════════════════════════════════════════════════════
        int logGroupY = statsY + 46;
        int logGroupH = 720 - logGroupY - pad;

        grpLog = new GroupBox
        {
            Text      = "  Nhật ký xử lý  ",
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Location  = new Point(pad, logGroupY),
            Size      = new Size(fW - pad * 2, logGroupH),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            Padding   = new Padding(gap, gap + 4, gap, gap),
        };

        // Hidden label kept for compat — log title is now the GroupBox header
        lblLog = new Label { Visible = false, Text = "" };

        rtbLog = new RichTextBox
        {
            Name        = nameof(rtbLog),
            Location    = new Point(gap, 28),
            Size        = new Size(fW - pad * 2 - gap * 2 - 4, logGroupH - 46),
            ReadOnly    = true,
            BackColor   = Color.FromArgb(22, 22, 30),
            ForeColor   = Color.FromArgb(180, 255, 180),
            Font        = new Font("Consolas", 10.5f),
            ScrollBars  = RichTextBoxScrollBars.Vertical,
            BorderStyle = BorderStyle.None,
            Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
        };

        grpLog.Controls.Add(rtbLog);

        // ═══════════════════════════════════════════════════════════════════════
        // Form
        // ═══════════════════════════════════════════════════════════════════════
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(fW, 720);
        MinimumSize         = new Size(860, 580);
        FormBorderStyle     = FormBorderStyle.Sizable;
        MaximizeBox         = true;
        Text                = "Medical Record Cleaner – Làm sạch dữ liệu y khoa";
        StartPosition       = FormStartPosition.CenterScreen;
        Padding             = new Padding(4);

        Controls.AddRange(new Control[]
        {
            grpFolders,
            btnProcess, btnCancel,
            progressBar, lblCurrentFile,
            pnlStats,
            lblLog, grpLog,
        });
    }
}
