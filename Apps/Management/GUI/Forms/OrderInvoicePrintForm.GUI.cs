using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using TrangSach.Shared.DTO;

namespace TrangSach.Management.GUI;

public sealed class OrderInvoicePrintForm : Form
{
    private readonly ManagerOrderRowDto _order;
    private readonly PrintPreviewControl _preview = new();
    private readonly PrintDocument _doc = new();
    private readonly ToolStrip _toolBar = new();

    public OrderInvoicePrintForm(ManagerOrderRowDto order)
    {
        _order = order;

        Text = $"Hóa đơn bán hàng - {_order.Id}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        WindowState = FormWindowState.Normal;
        Size = new Size(860, 850);
        MinimumSize = new Size(650, 600);
        BackColor = Color.White;

        _doc.DocumentName = $"HoaDon_{_order.Id}";
        _doc.PrintPage += OnPrintPage;

        InitComponents();
    }

    private void InitComponents()
    {
        _toolBar.GripStyle = ToolStripGripStyle.Hidden;
        _toolBar.BackColor = Color.FromArgb(248, 250, 252);
        _toolBar.Padding = new Padding(8, 4, 8, 4);

        var btnPrint = new ToolStripButton(" In hóa đơn (Print)")
        {
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 111, 88),
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            Padding = new Padding(8, 4, 8, 4)
        };
        btnPrint.Click += (_, _) =>
        {
            using var printDlg = new PrintDialog { Document = _doc, UseEXDialog = true };
            if (printDlg.ShowDialog(this) == DialogResult.OK)
            {
                try { _doc.Print(); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Không thể in: {ex.Message}", "Lỗi in ấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        };

        var btnZoomIn = new ToolStripButton(" Phóng to (+)")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            Padding = new Padding(6, 4, 6, 4)
        };
        btnZoomIn.Click += (_, _) => _preview.Zoom = Math.Min(3.0, _preview.Zoom + 0.2);

        var btnZoomOut = new ToolStripButton(" Thu nhỏ (-)")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            Padding = new Padding(6, 4, 6, 4)
        };
        btnZoomOut.Click += (_, _) => _preview.Zoom = Math.Max(0.5, _preview.Zoom - 0.2);

        var btnClose = new ToolStripButton("Đóng")
        {
            Alignment = ToolStripItemAlignment.Right,
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            Padding = new Padding(12, 4, 12, 4)
        };
        btnClose.Click += (_, _) => Close();

        _toolBar.Items.AddRange(new ToolStripItem[] { btnPrint, new ToolStripSeparator(), btnZoomIn, btnZoomOut, btnClose });

        _preview.Dock = DockStyle.Fill;
        _preview.Document = _doc;
        _preview.Zoom = 1.0;
        _preview.BackColor = Color.FromArgb(220, 226, 235);

        Controls.Add(_preview);
        Controls.Add(_toolBar);
    }

    private void OnPrintPage(object sender, PrintPageEventArgs e)
    {
        var g = e.Graphics;
        if (g == null) return;

        using var fontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        using var fontSub = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        using var fontSubBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var fontHead = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var fontBody = new Font("Segoe UI", 9F, FontStyle.Regular);
        using var fontBodyBold = new Font("Segoe UI", 9F, FontStyle.Bold);
        using var fontTotal = new Font("Segoe UI", 11F, FontStyle.Bold);

        using var brushDark = new SolidBrush(Color.FromArgb(30, 41, 59));
        using var brushGreen = new SolidBrush(Color.FromArgb(31, 111, 88));
        using var brushMuted = new SolidBrush(Color.FromArgb(100, 116, 139));
        using var penLine = new Pen(Color.FromArgb(226, 232, 240), 1);
        using var penThick = new Pen(Color.FromArgb(31, 111, 88), 2);
        using var brushHeaderBg = new SolidBrush(Color.FromArgb(241, 245, 249));

        float left = e.MarginBounds.Left;
        float right = e.MarginBounds.Right;
        float width = e.MarginBounds.Width;
        float top = e.MarginBounds.Top;
        float y = top;

        // 1. Tiêu đề hiệu sách
        var sfCenter = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString("NHÀ SÁCH TRANG SÁCH", fontTitle, brushGreen, left + width / 2, y, sfCenter);
        y += 28;
        g.DrawString("Hệ thống phát hành sách & Văn hóa phẩm chuyên nghiệp", fontSub, brushMuted, left + width / 2, y, sfCenter);
        y += 18;
        g.DrawString("Địa chỉ: 54 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng · Hotline: 1900 6868", fontSub, brushMuted, left + width / 2, y, sfCenter);
        y += 24;

        g.DrawLine(penThick, left, y, right, y);
        y += 16;

        // 2. Tên phiếu
        g.DrawString("HÓA ĐƠN BÁN LẺ", new Font("Segoe UI", 14F, FontStyle.Bold), brushDark, left + width / 2, y, sfCenter);
        y += 24;
        g.DrawString($"Mã HĐ: {_order.Id}  ·  Ngày lập: {_order.CreatedAt.ToLocalTime():dd/MM/yyyy HH:mm}", fontSub, brushDark, left + width / 2, y, sfCenter);
        y += 26;

        // 3. Thông tin khách hàng & Nhân viên
        float colMid = left + width * 0.55f;
        g.DrawString("Khách hàng:", fontSubBold, brushDark, left, y);
        g.DrawString(_order.CustomerName, fontSub, brushDark, left + 90, y);

        g.DrawString("Thu ngân:", fontSubBold, brushDark, colMid, y);
        g.DrawString(string.IsNullOrWhiteSpace(_order.EmployeeName) ? "Tại quầy" : _order.EmployeeName, fontSub, brushDark, colMid + 75, y);
        y += 20;

        g.DrawString("Điện thoại:", fontSubBold, brushDark, left, y);
        g.DrawString(string.IsNullOrWhiteSpace(_order.ReceiverPhone) ? "Chưa có" : _order.ReceiverPhone, fontSub, brushDark, left + 90, y);

        g.DrawString("Hình thức TT:", fontSubBold, brushDark, colMid, y);
        var pm = _order.PaymentMethod == "BankTransfer" ? "Chuyển khoản ngân hàng" : "Tiền mặt (COD)";
        g.DrawString(pm, fontSub, brushDark, colMid + 95, y);
        y += 20;

        g.DrawString("Địa chỉ:", fontSubBold, brushDark, left, y);
        g.DrawString(string.IsNullOrWhiteSpace(_order.ShippingAddress) ? "Nhận tại quầy" : _order.ShippingAddress, fontSub, brushDark, left + 90, y);

        g.DrawString("Tình trạng TT:", fontSubBold, brushDark, colMid, y);
        string payDisplay;
        if (string.Equals(_order.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(_order.OrderStatus, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            payDisplay = _order.PaymentMethod == "BankTransfer" ? "ĐÃ THANH TOÁN (Chuyển khoản)" : "ĐÃ THANH TOÁN (Tiền mặt)";
        }
        else if (_order.PaymentMethod == "CashOnDelivery")
        {
            payDisplay = "Thu tiền khi giao hàng (COD)";
        }
        else
        {
            payDisplay = "Chờ xác nhận thanh toán";
        }
        g.DrawString(payDisplay, fontSubBold, brushDark, colMid + 95, y);
        y += 30;

        // 4. Bảng chi tiết mặt hàng
        float colNo = left;
        float wNo = 40;
        float colQty = right - 380;
        float wQty = 45;
        float colOrig = colQty + wQty;
        float wOrig = 100;
        float colPrice = colOrig + wOrig;
        float wPrice = 115;
        float colTotal = colPrice + wPrice;
        float wTotal = right - colTotal;
        float colTitle = colNo + wNo;
        float wTitle = colQty - colTitle;

        // Header bảng
        g.FillRectangle(brushHeaderBg, left, y, width, 28);
        g.DrawRectangle(penLine, left, y, width, 28);

        var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        var sfCenterAlign = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        g.DrawString("STT", fontHead, brushDark, new RectangleF(colNo, y, wNo, 28), sfCenterAlign);
        g.DrawString("Tên sách / Sản phẩm", fontHead, brushDark, new RectangleF(colTitle + 8, y, wTitle - 12, 28), sfLeft);
        g.DrawString("SL", fontHead, brushDark, new RectangleF(colQty, y, wQty, 28), sfCenterAlign);
        g.DrawString("Giá gốc", fontHead, brushDark, new RectangleF(colOrig, y, wOrig - 8, 28), sfRight);
        g.DrawString("Đơn giá bán", fontHead, brushDark, new RectangleF(colPrice, y, wPrice - 8, 28), sfRight);
        g.DrawString("Thành tiền", fontHead, brushDark, new RectangleF(colTotal, y, wTotal - 8, 28), sfRight);
        y += 28;

        // Các dòng sách
        int index = 1;
        foreach (var line in _order.Lines)
        {
            float rowH = 28;
            g.DrawRectangle(penLine, left, y, width, rowH);

            g.DrawString(index.ToString(), fontBody, brushDark, new RectangleF(colNo, y, wNo, rowH), sfCenterAlign);

            var bookTitle = line.Title;
            if (bookTitle.Length > 40) bookTitle = bookTitle.Substring(0, 37) + "...";
            g.DrawString(bookTitle, fontBody, brushDark, new RectangleF(colTitle + 8, y, wTitle - 12, rowH), sfLeft);

            g.DrawString(line.Quantity.ToString(), fontBody, brushDark, new RectangleF(colQty, y, wQty, rowH), sfCenterAlign);

            var origPrice = line.OriginalPrice > 0 ? line.OriginalPrice : line.UnitPrice;
            g.DrawString($"{origPrice:N0} ₫", fontBody, brushMuted, new RectangleF(colOrig, y, wOrig - 8, rowH), sfRight);

            var priceText = $"{line.UnitPrice:N0} ₫";
            if (line.DiscountPercent > 0)
            {
                priceText += $" (-{line.DiscountPercent:0.#}%)";
            }
            g.DrawString(priceText, fontBody, brushDark, new RectangleF(colPrice, y, wPrice - 8, rowH), sfRight);
            g.DrawString($"{line.LineTotal:N0} ₫", fontBodyBold, brushDark, new RectangleF(colTotal, y, wTotal - 8, rowH), sfRight);

            y += rowH;
            index++;
        }

        y += 18;

        // 5. Khối tổng kết thanh toán (Định dạng khung viền chuyên nghiệp, căn 2 cột chuẩn xác)
        float sumBoxW = 380;
        float sumBoxX = right - sumBoxW;
        float labelW = 200;
        float valW = sumBoxW - labelW - 12;
        float valX = sumBoxX + labelW;

        decimal totalOriginal = _order.TotalAmount + _order.DiscountAmount;

        // Dòng: Tổng số lượng
        g.DrawString("Tổng số lượng:", fontSub, brushDark, new RectangleF(sumBoxX, y, labelW, 20), sfLeft);
        g.DrawString($"{_order.ItemCount} quyển", fontSubBold, brushDark, new RectangleF(valX, y, valW, 20), sfRight);
        y += 22;

        // Dòng: Tổng tiền hàng (gốc)
        g.DrawString("Tổng tiền hàng (gốc):", fontSub, brushDark, new RectangleF(sumBoxX, y, labelW, 20), sfLeft);
        g.DrawString($"{totalOriginal:N0} VNĐ", fontSubBold, brushDark, new RectangleF(valX, y, valW, 20), sfRight);
        y += 22;

        if (_order.DiscountAmount > 0)
        {
            using var brushRed = new SolidBrush(Color.FromArgb(198, 40, 40));
            // Dòng: Giảm trừ khuyến mãi
            g.DrawString("Giảm trừ khuyến mãi:", fontSubBold, brushRed, new RectangleF(sumBoxX, y, labelW, 20), sfLeft);
            g.DrawString($"-{_order.DiscountAmount:N0} VNĐ", fontSubBold, brushRed, new RectangleF(valX, y, valW, 20), sfRight);
            y += 24;

            if (!string.IsNullOrWhiteSpace(_order.DiscountDescription))
            {
                using var fontSmall = new Font("Segoe UI", 8.5F, FontStyle.Italic);
                var noteText = $"Chi tiết: {_order.DiscountDescription}";
                // Đo kích thước thực tế của chuỗi khi wrap theo chiều rộng sumBoxW
                var noteSize = g.MeasureString(noteText, fontSmall, (int)sumBoxW);
                float noteH = Math.Max(noteSize.Height + 4, 22);
                g.DrawString(noteText, fontSmall, brushRed, new RectangleF(sumBoxX, y, sumBoxW, noteH));
                y += noteH + 4;
            }
        }

        // Đường gạch nét đứt trước dòng tổng thanh toán
        using var penDash = new Pen(Color.FromArgb(203, 213, 225), 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
        g.DrawLine(penDash, sumBoxX, y + 2, right, y + 2);
        y += 10;

        // Dòng: Tổng cộng thanh toán
        g.DrawString("Tổng cộng thanh toán:", fontTotal, brushGreen, new RectangleF(sumBoxX, y, labelW, 24), sfLeft);
        g.DrawString($"{_order.TotalAmount:N0} VNĐ", fontTotal, brushGreen, new RectangleF(valX, y, valW, 24), sfRight);
        y += 35;

        // 6. Chữ ký & Lời cảm ơn
        g.DrawLine(penLine, left, y, right, y);
        y += 24;

        // Vị trí 2 cột chữ ký: 1 cột nằm phía trái, 1 cột nằm phía phải (căn lề trang nhã, không dồn sát)
        float signBoxW = 200;
        float buyerCenterX = left + 110;
        float sellerCenterX = right - 110;

        using var fontSignTitle = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var fontSignSub = new Font("Segoe UI", 8.5F, FontStyle.Italic);

        // Tiêu đề người ký
        g.DrawString("Người mua hàng", fontSignTitle, brushDark, buyerCenterX, y, sfCenter);
        g.DrawString("Người lập hóa đơn", fontSignTitle, brushDark, sellerCenterX, y, sfCenter);
        y += 18;

        // Chú thích (Ký và ghi rõ họ tên)
        g.DrawString("(Ký, ghi rõ họ tên)", fontSignSub, brushMuted, buyerCenterX, y, sfCenter);
        g.DrawString("(Ký, đóng dấu nếu có)", fontSignSub, brushMuted, sellerCenterX, y, sfCenter);

        // Khoảng trống ký tên (100px) tạo không gian thoáng đãng
        y += 105;

        // Lời cảm ơn cuối trang
        g.DrawString("Cảm ơn Quý khách và Hẹn gặp lại!", fontSubBold, brushGreen, left + width / 2, y, sfCenter);

        e.HasMorePages = false;
    }
}
