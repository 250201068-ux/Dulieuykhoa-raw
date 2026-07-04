using MedicalRecordCleaner.Interfaces;

namespace MedicalRecordCleaner.UI;

/// <summary>
/// Main application window. Responsibilities: folder selection, start
/// processing, update ProgressBar, display status. All business logic
/// is delegated to <see cref="IDocumentProcessingService"/>.
/// </summary>
public partial class Form1 : Form
{
    private readonly IDocumentProcessingService _processingService;
    private CancellationTokenSource? _cts;

    public Form1(IDocumentProcessingService processingService)
    {
        _processingService = processingService;
        InitializeComponent();
    }

    // ── Folder browsing ─────────────────────────────────────────────────────

    private void btnBrowseInput_Click(object sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Chọn thư mục chứa hồ sơ bệnh án",
            UseDescriptionForTitle = true,
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            txtInputFolder.Text = dlg.SelectedPath;
    }

    private void btnBrowseOutput_Click(object sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Chọn thư mục lưu kết quả",
            UseDescriptionForTitle = true,
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            txtOutputFolder.Text = dlg.SelectedPath;
    }

    // ── Processing ──────────────────────────────────────────────────────────

    private async void btnProcess_Click(object sender, EventArgs e)
    {
        if (!ValidateFolders()) return;

        SetUiBusy(true);
        rtbLog.Clear();
        progressBar.Value = 0;

        _cts = new CancellationTokenSource();
        var progress = new Progress<ProcessingProgress>(OnProgress);

        AppendLog("▶ Bắt đầu xử lý...", Color.Cyan);

        try
        {
            await _processingService.ProcessAsync(
                txtInputFolder.Text.Trim(),
                txtOutputFolder.Text.Trim(),
                progress,
                _cts.Token);

            SetStatusDone();
        }
        catch (OperationCanceledException)
        {
            SetStatus("⛔ Đã hủy.", Color.Orange);
            AppendLog("⛔ Người dùng đã hủy xử lý.", Color.Orange);
        }
        catch (Exception ex)
        {
            SetStatus("❌ Lỗi nghiêm trọng.", Color.Firebrick);
            AppendLog($"❌ Lỗi: {ex.Message}", Color.Tomato);
        }
        finally
        {
            SetUiBusy(false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        _cts?.Cancel();
        btnCancel.Enabled = false;
    }

    // ── Progress callback ────────────────────────────────────────────────────

    private void OnProgress(ProcessingProgress p)
    {
        progressBar.Maximum = Math.Max(p.Total, 1);
        progressBar.Value   = Math.Min(p.Processed, p.Total);

        lblCurrentFile.Text   = $"Đang xử lý: {p.CurrentFile}";
        lblTotalCount.Text    = $"Tổng: {p.Total}";
        lblSuccessCount.Text  = $"✔ Thành công: {p.Processed - p.Failed}";
        lblFailCount.Text     = $"✖ Lỗi: {p.Failed}";

        SetStatus($"⚙ Đang xử lý... ({p.Processed}/{p.Total})", Color.DodgerBlue);

        var logColor = p.Failed > 0 && p.Processed == p.Total
            ? Color.Orange
            : Color.LightGreen;

        AppendLog(
            p.Failed > 0 && p.LastFailed
                ? $"  ✖ [{p.Processed}/{p.Total}] FAILED: {p.CurrentFile}"
                : $"  ✔ [{p.Processed}/{p.Total}] {p.CurrentFile}",
            p.LastFailed ? Color.Tomato : Color.LightGreen);
    }

    private void SetStatusDone()
    {
        int success = progressBar.Value - int.Parse(lblFailCount.Text.Replace("✖ Lỗi: ", ""));
        int failed  = int.Parse(lblFailCount.Text.Replace("✖ Lỗi: ", ""));
        int total   = progressBar.Maximum;

        lblCurrentFile.Text = "";
        progressBar.Value   = progressBar.Maximum;

        if (failed == 0)
        {
            SetStatus("✅ Hoàn tất!", Color.LimeGreen);
            AppendLog($"✅ Hoàn tất! {total} tệp đã được xử lý thành công.", Color.LimeGreen);
        }
        else
        {
            SetStatus($"⚠ Hoàn tất với {failed} lỗi.", Color.Gold);
            AppendLog($"⚠ Hoàn tất: {total - failed} thành công, {failed} lỗi. Xem error.log trong thư mục đầu ra.", Color.Gold);
        }
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private void SetStatus(string text, Color color)
    {
        lblStatus.Text      = text;
        lblStatus.ForeColor = color;
    }

    private void AppendLog(string line, Color color)
    {
        rtbLog.SelectionStart  = rtbLog.TextLength;
        rtbLog.SelectionLength = 0;
        rtbLog.SelectionColor  = color;
        rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {line}{Environment.NewLine}");
        rtbLog.ScrollToCaret();
    }

    private bool ValidateFolders()
    {
        if (string.IsNullOrWhiteSpace(txtInputFolder.Text))
        {
            MessageBox.Show("Vui lòng chọn thư mục đầu vào.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (!Directory.Exists(txtInputFolder.Text.Trim()))
        {
            MessageBox.Show("Thư mục đầu vào không tồn tại.", "Thư mục không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtOutputFolder.Text))
        {
            MessageBox.Show("Vui lòng chọn thư mục đầu ra.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void SetUiBusy(bool busy)
    {
        btnProcess.Enabled      = !busy;
        btnBrowseInput.Enabled  = !busy;
        btnBrowseOutput.Enabled = !busy;
        btnCancel.Enabled       = busy;
    }
}
