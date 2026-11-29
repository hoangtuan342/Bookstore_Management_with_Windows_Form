using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using TrangSach.Shared.DTO;

namespace TrangSach.Management.GUI;

public sealed class FinanceChartsForm : Form
{
    private static readonly Color Ink = Color.FromArgb(52, 79, 61);
    private static readonly Color Green = Color.FromArgb(69, 107, 80);
    private static readonly Color Gold = Color.FromArgb(212, 162, 104);
    private static readonly Color Blue = Color.FromArgb(64, 115, 158);
    private static readonly Color Red = Color.FromArgb(192, 57, 43);
    private static readonly Color Muted = Color.FromArgb(129, 135, 125);
    private static readonly Color Line = Color.FromArgb(231, 233, 226);

    public FinanceChartsForm(ManagerReportDto report, int defaultSection = 1, int selectedYear5b = 2026, int timeViewIndex5b = 0, int selectedYear5d = 2026)
    {
        Text = "BIỂU ĐỒ THỐNG KÊ TÀI CHÍNH (MỤC 5)";
        StartPosition = FormStartPosition.CenterParent;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 650);
        BackColor = Color.FromArgb(247, 248, 244);

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(16),
            BackColor = BackColor
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Thanh chuyển tab chọn biểu đồ
        var tabButtonsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Appearance = TabAppearance.FlatButtons,
            ItemSize = new Size(0, 1),
            SizeMode = TabSizeMode.Fixed
        };

        // Tab 1: 5.a (Thu - Chi - Lợi nhuận kỳ)
        var tab5a = new TabPage();
        tab5a.Controls.Add(new Chart5aPanel(report) { Dock = DockStyle.Fill });
        tabs.TabPages.Add(tab5a);

        // Tab 2: 5.b (Theo Quý / Tháng / Năm)
        var tab5b = new TabPage();
        tab5b.Controls.Add(new Chart5bPanel(report, selectedYear5b, timeViewIndex5b) { Dock = DockStyle.Fill });
        tabs.TabPages.Add(tab5b);

        // Tab 3: 5.c (Nhân viên & Khách hàng) - bố cục dọc có thanh cuộn mượt mà
        var tab5c = new TabPage { AutoScroll = true, BackColor = Color.White };
        var pnl5c = new Chart5cPanel(report) { Dock = DockStyle.Top, Height = 760, BackColor = Color.White };
        tab5c.Controls.Add(pnl5c);
        tabs.TabPages.Add(tab5c);

        // Tab 4: 5.d (Sản phẩm theo Quý)
        var tab5d = new TabPage();
        tab5d.Controls.Add(new Chart5dPanel(report, selectedYear5d) { Dock = DockStyle.Fill });
        tabs.TabPages.Add(tab5d);

        Button CreateTabBtn(string text, int tabIndex)
        {
            var btn = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Line;

            void UpdateVisual()
            {
                if (tabs.SelectedIndex == tabIndex)
                {
                    btn.BackColor = Green;
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Ink;
                }
            }

            btn.Click += (_, _) =>
            {
                tabs.SelectedIndex = tabIndex;
                foreach (Control c in tabButtonsPanel.Controls)
                    if (c is Button b)
                    {
                        b.BackColor = Color.White;
                        b.ForeColor = Ink;
                    }
                btn.BackColor = Green;
                btn.ForeColor = Color.White;
            };

            UpdateVisual();
            return btn;
        }

        tabButtonsPanel.Controls.Add(CreateTabBtn("5.a) Thu - Chi - Lợi nhuận", 0));
        tabButtonsPanel.Controls.Add(CreateTabBtn("5.b) Diễn biến Tháng/Quý/Năm", 1));
        tabButtonsPanel.Controls.Add(CreateTabBtn("5.c) Nhân viên & Khách hàng", 2));
        tabButtonsPanel.Controls.Add(CreateTabBtn("5.d) Top Sản phẩm theo Quý", 3));

        // Nút In / Xuất PDF Biểu đồ
        var btnExportPdf = new Button
        {
            Text = "🖨 In / Xuất PDF",
            Height = 36,
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(238, 245, 240),
            ForeColor = Green,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(24, 0, 0, 0)
        };
        btnExportPdf.FlatAppearance.BorderColor = Green;
        btnExportPdf.FlatAppearance.BorderSize = 1;
        btnExportPdf.Click += (_, _) => PrintCurrentChartToPdf(tabs);
        tabButtonsPanel.Controls.Add(btnExportPdf);

        // Nút Đóng
        var btnClose = new Button
        {
            Text = "Đóng",
            Height = 36,
            Width = 90,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(235, 238, 235),
            ForeColor = Ink,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(8, 0, 0, 0)
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (_, _) => Close();
        tabButtonsPanel.Controls.Add(btnClose);

        mainLayout.Controls.Add(tabButtonsPanel, 0, 0);
        mainLayout.Controls.Add(tabs, 0, 1);
        Controls.Add(mainLayout);

        // Chuyển tab mặc định
        if (defaultSection >= 0 && defaultSection < tabs.TabPages.Count)
        {
            tabs.SelectedIndex = defaultSection;
            for (int i = 0; i < tabButtonsPanel.Controls.Count; i++)
            {
                if (tabButtonsPanel.Controls[i] is Button b && i < 4)
                {
                    b.BackColor = (i == defaultSection) ? Green : Color.White;
                    b.ForeColor = (i == defaultSection) ? Color.White : Ink;
                }
            }
        }
    }

    private void PrintCurrentChartToPdf(TabControl tabs)
    {
        var currentTab = tabs.SelectedTab;
        if (currentTab == null) return;

        // Tìm panel biểu đồ tương ứng trong tab hiện tại
        Control? chartControl = null;
        foreach (Control c in currentTab.Controls)
        {
            if (c is Chart5aPanel or Chart5bPanel or Chart5cPanel or Chart5dPanel)
            {
                chartControl = c;
                break;
            }
        }
        chartControl ??= currentTab;

        int renderW = Math.Max(chartControl.Width, 1100);
        int renderH = Math.Max(chartControl.Height, 750);

        var bmp = new Bitmap(renderW, renderH);
        chartControl.DrawToBitmap(bmp, new Rectangle(0, 0, renderW, renderH));

        var printDoc = new PrintDocument();
        string tabTitle = tabs.SelectedIndex switch
        {
            0 => "BieuDo_5a_ThuChiLoiNhuan",
            1 => "BieuDo_5b_DienBienTaiChinh",
            2 => "BieuDo_5c_NhanVienKhachHang",
            3 => "BieuDo_5d_SanPhamTieuBieu",
            _ => "BieuDo_ThongKe"
        };
        printDoc.DocumentName = $"{tabTitle}_{DateTime.Now:yyyyMMdd_HHmmss}";

        // Ưu tiên chọn máy in PDF (Microsoft Print to PDF) nếu có sẵn
        foreach (string printer in PrinterSettings.InstalledPrinters)
        {
            if (printer.Contains("PDF", StringComparison.OrdinalIgnoreCase))
            {
                printDoc.PrinterSettings.PrinterName = printer;
                break;
            }
        }

        // Đặt hướng trang ngang (Landscape) và thu nhỏ lề trang xuống 30 (khoảng 7.5mm) để tận dụng tối đa diện tích khổ giấy A4
        printDoc.DefaultPageSettings.Landscape = true;
        printDoc.DefaultPageSettings.Margins = new Margins(30, 30, 30, 30);

        printDoc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            var g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;

            // Sử dụng toàn bộ diện tích trang trừ đi lề 30px
            var pageRect = e.MarginBounds;
            float scale = Math.Min((float)pageRect.Width / bmp.Width, (float)pageRect.Height / bmp.Height);
            float drawW = bmp.Width * scale;
            float drawH = bmp.Height * scale;
            float drawX = pageRect.Left + (pageRect.Width - drawW) / 2;
            float drawY = pageRect.Top + (pageRect.Height - drawH) / 2;

            g.DrawImage(bmp, drawX, drawY, drawW, drawH);
            e.HasMorePages = false;
        };

        // Mở cửa sổ Xem trước bản in (Print Preview) trước khi xuất file / in ấn
        using var previewDlg = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false
        };
        previewDlg.Text = $"Xem trước bản in / PDF - {tabTitle}";

        try
        {
            previewDlg.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể mở bản xem trước: {ex.Message}", "Lỗi xem trước", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // Dọn dẹp tài nguyên
            printDoc.Dispose();
            bmp.Dispose();
        }
    }

    // =========================================================================
    // 5.a PANEL BIỂU ĐỒ THU - CHI - LỢI NHUẬN
    // =========================================================================
    private sealed class Chart5aPanel(ManagerReportDto report) : Panel
    {
        public Chart5aPanel() : this(null!) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            g.FillRectangle(Brushes.White, rect);

            decimal thu = report?.Revenue ?? 0;
            decimal chi = report?.PurchaseSpend ?? 0;
            decimal lai = report?.EstimatedGrossProfit ?? (thu - chi);

            // Tiêu đề
            using var fontTitle = new Font("Segoe UI", 13, FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", 9.5f);
            using var brushInk = new SolidBrush(Ink);
            using var brushMuted = new SolidBrush(Muted);

            g.DrawString($"BIỂU ĐỒ 5.a: TỔNG QUAN THU - CHI - LỢI NHUẬN ({report?.FromDate:dd/MM/yyyy} – {report?.ToDate:dd/MM/yyyy})", fontTitle, brushInk, 24, 20);
            g.DrawString($"Tổng doanh số bán hàng: {thu:N0} ₫  ·  Chi nhập kho: {chi:N0} ₫  ·  Lợi nhuận gộp: {lai:N0} ₫", fontSub, brushMuted, 24, 46);

            // Vẽ 3 cột tài chính
            float chartTop = 100;
            float chartBottom = rect.Height - 80;
            float chartHeight = chartBottom - chartTop;

            decimal minValDecimal = Math.Min(0m, lai);
            decimal maxValDecimal = Math.Max(Math.Max(thu, chi), Math.Max(lai, 1000000m)) * 1.2m;

            // Nếu lai < 0, ta cần baseline 0 nằm ở giữa/dưới biểu đồ
            float zeroY = chartBottom;
            float totalRange = (float)(maxValDecimal - minValDecimal);
            if (minValDecimal < 0)
            {
                zeroY = chartTop + ((float)maxValDecimal / totalRange) * chartHeight;
            }

            float colW = Math.Min(120, (rect.Width - 100) / 4);
            float startX = 80;

            var items = new (string Label, decimal Value, Color Col)[]
            {
                ("DOANH THU (HĐ)", thu, Green),
                ("CHI PHÍ (PNH)", chi, Red),
                ("LỢI NHUẬN GỘP", lai, lai >= 0 ? Blue : Color.FromArgb(217, 83, 79))
            };

            // Vẽ trục kẻ ngang
            using var penLine = new Pen(Line, 1) { DashStyle = DashStyle.Dash };
            using var penZero = new Pen(Ink, 1.5f);

            int gridSteps = 5;
            for (int i = 0; i <= gridSteps; i++)
            {
                float y = chartTop + i * (chartHeight / gridSteps);
                g.DrawLine(penLine, 50, y, rect.Width - 50, y);
                decimal v = maxValDecimal - (decimal)(i / (float)gridSteps) * (decimal)totalRange;
                g.DrawString($"{v:N0} ₫", fontSub, brushMuted, 52, y - 18);
            }

            // Đường Zero nổi bật nếu có số âm
            if (minValDecimal < 0)
            {
                g.DrawLine(penZero, 50, zeroY, rect.Width - 50, zeroY);
            }

            for (int i = 0; i < items.Length; i++)
            {
                var it = items[i];
                float x = startX + i * (colW + 70);
                float valH = Math.Abs((float)it.Value) / totalRange * chartHeight;
                float y = it.Value >= 0 ? zeroY - valH : zeroY;

                using var brushBar = new SolidBrush(it.Col);
                g.FillRectangle(brushBar, x, y, colW, Math.Max(valH, 3));

                // Viền bóng
                using var penBorder = new Pen(Color.FromArgb(40, 0, 0, 0), 1);
                g.DrawRectangle(penBorder, x, y, colW, Math.Max(valH, 3));

                // Số tiền trên hoặc dưới cột
                using var fontBold = new Font("Segoe UI", 10.5f, FontStyle.Bold);
                var valStr = $"{it.Value:N0} ₫";
                var szVal = g.MeasureString(valStr, fontBold);
                float valY = it.Value >= 0 ? y - 24 : y + valH + 6;
                g.DrawString(valStr, fontBold, it.Value >= 0 ? brushInk : brushBar, x + (colW - szVal.Width) / 2, valY);

                // Nhãn dưới cột
                var szLbl = g.MeasureString(it.Label, fontBold);
                g.DrawString(it.Label, fontBold, brushBar, x + (colW - szLbl.Width) / 2, chartBottom + 12);
            }
        }
    }

    // =========================================================================
    // 5.b PANEL BIỂU ĐỒ THEO THÁNG / QUÝ / NĂM
    // =========================================================================
    private sealed class Chart5bPanel(ManagerReportDto report, int year, int timeView) : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            g.FillRectangle(Brushes.White, rect);

            using var fontTitle = new Font("Segoe UI", 13, FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", 9.5f);
            using var fontBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var brushInk = new SolidBrush(Ink);
            using var brushMuted = new SolidBrush(Muted);

            string title = timeView == 0 ? $"BIỂU ĐỒ 5.b: DIỄN BIẾN THU - CHI - LỢI NHUẬN THEO 4 QUÝ (NĂM {year})"
                        : timeView == 1 ? $"BIỂU ĐỒ 5.b: DIỄN BIẾN THU - CHI - LỢI NHUẬN THEO 12 THÁNG (NĂM {year})"
                        : "BIỂU ĐỒ 5.b: DIỄN BIẾN TÀI CHÍNH QUA CÁC NĂM";

            g.DrawString(title, fontTitle, brushInk, 24, 20);
            g.DrawString("Cột Xanh: Doanh thu  ·  Cột Đỏ: Chi nhập hàng  ·  Đường Xanh Dương: Xu hướng Lợi nhuận", fontSub, brushMuted, 24, 46);

            // Dữ liệu
            var periods = new List<(string Name, decimal Thu, decimal Chi, decimal Lai)>();
            if (timeView == 0) // Theo quý
            {
                for (int q = 1; q <= 4; q++)
                {
                    var qr = report.RevenueByQuarter.FirstOrDefault(x => x.Year == year && x.Quarter == q);
                    decimal thu = qr?.Revenue ?? 0;
                    decimal chi = qr?.PurchaseSpend ?? 0;
                    decimal lai = qr?.EstimatedGrossProfit ?? (thu - chi);
                    periods.Add(($"Quý {q}", thu, chi, lai));
                }
            }
            else if (timeView == 1) // Theo tháng
            {
                for (int m = 1; m <= 12; m++)
                {
                    var mt = report.RevenueByMonth.FirstOrDefault(x => x.Year == year && x.Month == m);
                    decimal thu = mt?.Revenue ?? 0;
                    decimal chi = mt?.PurchaseSpend ?? 0;
                    decimal lai = mt?.EstimatedGrossProfit ?? (thu - chi);
                    periods.Add(($"T{m}", thu, chi, lai));
                }
            }
            else // Theo năm
            {
                var yearList = report.RevenueByYear.Select(m => m.Year).Distinct().OrderBy(y => y).ToList();
                if (yearList.Count == 0) yearList.Add(year);
                foreach (var y in yearList)
                {
                    var yr = report.RevenueByYear.FirstOrDefault(x => x.Year == y);
                    decimal thu = yr?.Revenue ?? 0;
                    decimal chi = yr?.PurchaseSpend ?? 0;
                    decimal lai = yr?.EstimatedGrossProfit ?? (thu - chi);
                    periods.Add(($"Năm {y}", thu, chi, lai));
                }
            }

            if (periods.Count == 0) return;

            float chartTop = 100;
            float chartBottom = rect.Height - 75;
            float chartHeight = chartBottom - chartTop;
            float chartLeft = 85;
            float chartRight = rect.Width - 40;
            float chartWidth = chartRight - chartLeft;

            decimal maxM = periods.Max(p => Math.Max(p.Thu, p.Chi));
            decimal minLai = periods.Min(p => p.Lai);

            // Xác định min và max cho trục Y
            decimal minValDecimal = minLai < 0 ? minLai * 1.25m : 0m;
            decimal maxValDecimal = (maxM <= 0 ? 1000000m : maxM * 1.25m);
            decimal totalRange = maxValDecimal - minValDecimal;
            if (totalRange <= 0) totalRange = 1000000m;

            // Tọa độ Y tương ứng với mốc 0 đ
            float zeroY = chartTop + (float)(maxValDecimal / totalRange) * chartHeight;

            // Hàm chuyển đổi giá trị số tiền ra tọa độ Y trên màn hình
            float GetY(decimal val) => chartTop + (float)((maxValDecimal - val) / totalRange) * chartHeight;

            // Trục ngang lưới mờ
            using var penLine = new Pen(Line, 1) { DashStyle = DashStyle.Dash };
            using var penZero = new Pen(Ink, 1.5f);

            int gridSteps = 5;
            for (int i = 0; i <= gridSteps; i++)
            {
                float y = chartTop + i * (chartHeight / gridSteps);
                g.DrawLine(penLine, chartLeft, y, chartRight, y);
                decimal v = maxValDecimal - (decimal)(i / (float)gridSteps) * totalRange;
                g.DrawString($"{v:N0} ₫", fontSub, brushMuted, 5, y - 8);
            }

            // Vẽ đường đậm tại mốc 0 đ
            g.DrawLine(penZero, chartLeft, zeroY, chartRight, zeroY);

            int n = periods.Count;
            float groupWidth = chartWidth / n;
            float barW = Math.Min(36, groupWidth / 3.2f);

            var linePoints = new List<PointF>();
            using var fontVal = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            for (int i = 0; i < n; i++)
            {
                var p = periods[i];
                float groupCenter = chartLeft + i * groupWidth + groupWidth / 2;

                // Cột Thu (Xanh) - Mọc từ mốc 0đ lên
                float yThu = GetY(p.Thu);
                float hThu = Math.Max(Math.Abs(zeroY - yThu), 2);
                float xThu = groupCenter - barW - 2;
                using var bThu = new SolidBrush(Green);
                g.FillRectangle(bThu, xThu, Math.Min(yThu, zeroY), barW, hThu);

                // Cột Chi (Đỏ) - Mọc từ mốc 0đ lên
                float yChi = GetY(p.Chi);
                float hChi = Math.Max(Math.Abs(zeroY - yChi), 2);
                float xChi = groupCenter + 2;
                using var bChi = new SolidBrush(Red);
                g.FillRectangle(bChi, xChi, Math.Min(yChi, zeroY), barW, hChi);

                // Điểm Lợi nhuận (Đúng tỷ lệ toạ độ trên toàn dải âm - dương)
                float yLai = GetY(p.Lai);
                linePoints.Add(new PointF(groupCenter, yLai));

                // Hiển thị nhãn giá trị lợi nhuận ngay tại điểm nút
                string laiStr = $"{(p.Lai >= 0 ? "+" : "")}{p.Lai:N0} ₫";
                using var bLai = new SolidBrush(p.Lai >= 0 ? Blue : Color.FromArgb(217, 83, 79));
                var szLai = g.MeasureString(laiStr, fontVal);
                float laiLabelY = p.Lai >= 0 ? yLai - 20 : yLai + 8;
                g.DrawString(laiStr, fontVal, bLai, groupCenter - szLai.Width / 2, laiLabelY);

                // Nhãn chu kỳ (Quý 1, Quý 2, ...)
                var szLbl = g.MeasureString(p.Name, fontBold);
                g.DrawString(p.Name, fontBold, brushInk, groupCenter - szLbl.Width / 2, chartBottom + 12);
            }

            // Vẽ đường Line Lợi nhuận
            if (linePoints.Count > 1)
            {
                using var penTrend = new Pen(Blue, 3.5f) { LineJoin = LineJoin.Round };
                g.DrawLines(penTrend, linePoints.ToArray());
                foreach (var pt in linePoints)
                {
                    g.FillEllipse(Brushes.White, pt.X - 6, pt.Y - 6, 12, 12);
                    using var bBlue = new SolidBrush(Blue);
                    g.FillEllipse(bBlue, pt.X - 4, pt.Y - 4, 8, 8);
                }
            }
        }
    }

    // =========================================================================
    // 5.c PANEL BIỂU ĐỒ NHÂN VIÊN & KHÁCH HÀNG (TOP PERFORMANCE)
    // =========================================================================
    private sealed class Chart5cPanel(ManagerReportDto report) : Panel
    {
        public Chart5cPanel() : this(null!) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            g.FillRectangle(Brushes.White, rect);

            using var fontTitle = new Font("Segoe UI", 13, FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", 9.5f);
            using var fontSection = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var brushInk = new SolidBrush(Ink);
            using var brushMuted = new SolidBrush(Muted);

            g.DrawString("BIỂU ĐỒ 5.c: XẾP HẠNG DOANH SỐ NHÂN VIÊN & KHÁCH HÀNG (TOP CONTRIBUTIONS)", fontTitle, brushInk, 24, 20);
            g.DrawString("So sánh tổng doanh số hóa đơn tạo bởi Nhân viên và chi tiêu của Khách hàng (Trình bày dọc)", fontSub, brushMuted, 24, 46);

            float contentW = rect.Width - 80;
            if (contentW < 400) contentW = 400;
            float startX = 30;

            // PHẦN 1: Top Nhân viên doanh thu (Nằm ở trên)
            float startY1 = 85;
            g.DrawString("1. Top Nhân viên doanh thu bán hàng", fontSection, new SolidBrush(Green), startX, startY1);
            float endY1 = DrawHorizontalBars(g, startX, startY1 + 30, contentW, report?.RevenueByEmployeeYear
                .GroupBy(e => e.EmployeeName)
                .Select(grp => (grp.Key, grp.Sum(x => x.Revenue), Green)).ToList() ?? []);

            // Đường phân cách nhẹ giữa 2 phần
            float lineY = endY1 + 18;
            using var penSeparator = new Pen(Line, 1) { DashStyle = DashStyle.Dash };
            g.DrawLine(penSeparator, startX, lineY, startX + contentW, lineY);

            // PHẦN 2: Top Khách hàng VIP (Nằm ngay bên dưới Nhân viên)
            float startY2 = lineY + 18;
            g.DrawString("2. Top Khách hàng chi tiêu nhiều nhất (VIP)", fontSection, new SolidBrush(Blue), startX, startY2);
            DrawHorizontalBars(g, startX, startY2 + 30, contentW, report?.RevenueByCustomerYear
                .GroupBy(c => c.CustomerName)
                .Select(grp => (grp.Key, grp.Sum(x => x.Revenue), Blue)).ToList() ?? []);
        }

        private static float DrawHorizontalBars(Graphics g, float left, float top, float width, List<(string Name, decimal Value, Color Col)> items)
        {
            var topList = items.OrderByDescending(x => x.Value).Take(6).ToList();
            if (topList.Count == 0)
            {
                using var fMuted = new Font("Segoe UI", 9.5f, FontStyle.Italic);
                using var bMuted = new SolidBrush(Muted);
                g.DrawString("Chưa có dữ liệu thống kê cho mục này.", fMuted, bMuted, left + 10, top + 5);
                return top + 35;
            }

            decimal maxVal = topList.Max(x => x.Value);
            if (maxVal <= 0) maxVal = 1000000m;

            using var fontRank = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var fontName = new Font("Segoe UI", 9.5f);
            using var fontVal = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var brushInk = new SolidBrush(Ink);

            float y = top;

            for (int i = 0; i < topList.Count; i++)
            {
                var item = topList[i];
                using var bCol = new SolidBrush(item.Col);

                // Dòng 1: Thứ hạng & Tên hiển thị bên trái
                string title = $"#{i + 1}. {item.Name}";
                g.DrawString(title, fontName, brushInk, left, y);

                // Dòng 1: Giá trị số tiền hiển thị bên phải căn phải
                string valStr = $"{item.Value:N0} ₫";
                var szVal = g.MeasureString(valStr, fontVal);
                g.DrawString(valStr, fontVal, bCol, left + width - szVal.Width, y);

                // Dòng 2: Thanh tiến độ (Bar mượt mà, chiều cao 10px)
                float barY = y + 22;
                float fullBarW = width;
                using var bTrack = new SolidBrush(Color.FromArgb(242, 244, 246));
                g.FillRectangle(bTrack, left, barY, fullBarW, 10);

                float barW = (float)(item.Value / maxVal) * fullBarW;
                g.FillRectangle(bCol, left, barY, Math.Max(barW, 8), 10);

                y += 44;
            }

            return y;
        }
    }

    // =========================================================================
    // 5.d PANEL BIỂU ĐỒ SẢN PHẨM THEO QUÝ & NĂM
    // =========================================================================
    private sealed class Chart5dPanel(ManagerReportDto report, int year) : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            g.FillRectangle(Brushes.White, rect);

            using var fontTitle = new Font("Segoe UI", 13, FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", 9.5f);
            using var fontBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var brushInk = new SolidBrush(Ink);
            using var brushMuted = new SolidBrush(Muted);

            g.DrawString($"BIỂU ĐỒ 5.d: TOP SẢN PHẨM ĐÓNG GÓP DOANH THU LỚN NHẤT (NĂM {year})", fontTitle, brushInk, 24, 20);
            g.DrawString("Tỷ trọng và doanh số thực tế của các đầu sách được tiêu thụ nhiều nhất", fontSub, brushMuted, 24, 46);

            var topBooks = report.ProductSalesByQuarter
                .Where(p => p.Year == year)
                .GroupBy(p => p.Title)
                .Select(grp => new { Title = grp.Key, Total = grp.Sum(x => x.Revenue), Qty = grp.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Total)
                .Take(6)
                .ToList();

            if (topBooks.Count == 0)
            {
                g.DrawString($"Chưa có dữ liệu tiêu thụ sản phẩm cho năm {year}.", fontSub, brushMuted, 30, 90);
                return;
            }

            // Vẽ bảng Bar ngang đẹp mắt
            float left = 40;
            float top = 95;
            float maxW = rect.Width - 300;
            decimal maxRev = topBooks.Max(b => b.Total);
            if (maxRev <= 0) maxRev = 1000000m;

            Color[] colors = [Green, Blue, Gold, Color.FromArgb(142, 68, 173), Color.FromArgb(230, 126, 34), Color.FromArgb(22, 160, 133)];

            for (int i = 0; i < topBooks.Count; i++)
            {
                var b = topBooks[i];
                var col = colors[i % colors.Length];

                // Thứ tự & Tên sách
                g.DrawString($"#{i + 1}. {b.Title}", fontBold, brushInk, left, top);

                float barW = (float)(b.Total / maxRev) * maxW;
                using var brushBar = new SolidBrush(col);
                g.FillRectangle(brushBar, left, top + 22, Math.Max(barW, 10), 22);

                // Số tiền & Số cuốn bán
                g.DrawString($"{b.Total:N0} ₫ ({b.Qty} cuốn)", fontBold, brushBar, left + barW + 10, top + 24);

                top += 60;
            }
        }
    }
}
