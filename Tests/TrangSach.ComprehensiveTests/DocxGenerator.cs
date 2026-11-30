using System;
using System.IO;
using NPOI.XWPF.UserModel;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace TrangSach.ComprehensiveTests;

public static class DocxGenerator
{
    public static void Generate50PercentDocx(string outputPath)
    {
        using var doc = new XWPFDocument();

        // 1. Tiêu đề lớn
        var titleP = doc.CreateParagraph();
        titleP.Alignment = ParagraphAlignment.CENTER;
        titleP.SpacingBefore = 200;
        titleP.SpacingAfter = 100;
        var rTitle = titleP.CreateRun();
        rTitle.IsBold = true;
        rTitle.FontSize = 24;
        rTitle.FontFamily = "Segoe UI";
        rTitle.SetColor("1E3A8A"); // Navy blue
        rTitle.SetText("TỔNG HỢP MÃ NGUỒN CHẤM ĐIỂM - GÓI 50%");

        var subTitleP = doc.CreateParagraph();
        subTitleP.Alignment = ParagraphAlignment.CENTER;
        subTitleP.SpacingAfter = 300;
        var rSub = subTitleP.CreateRun();
        rSub.IsItalic = true;
        rSub.FontSize = 13;
        rSub.FontFamily = "Segoe UI";
        rSub.SetColor("4B5563");
        rSub.SetText("Hệ thống Quản lý Cửa hàng Sách - Kiến trúc 3 Lớp Chuẩn (GUI - BUS - DAO)");

        // Info box
        var infoTable = doc.CreateTable(4, 2);
        infoTable.Width = 5000;
        SetTableCell(infoTable, 0, 0, "Dự án:", true);
        SetTableCell(infoTable, 0, 1, "Hệ Thống Quản Lý Cửa Hàng Sách (C# .NET 10 WinForms + SQL Server)", false);
        SetTableCell(infoTable, 1, 0, "Mục tiêu chấm:", true);
        SetTableCell(infoTable, 1, 1, "Gói 50% Điểm (CRUD các thực thể cơ bản qua 3 tầng GUI - BUS - DAO)", false);
        SetTableCell(infoTable, 2, 0, "Thực thể bao quát:", true);
        SetTableCell(infoTable, 2, 1, "Sách (Books), Khách hàng (Customers), Nhân viên (Employees), Hóa đơn (Orders), Khuyến mãi & Voucher (Promotions)", false);
        SetTableCell(infoTable, 3, 0, "Thời gian biên soạn:", true);
        SetTableCell(infoTable, 3, 1, DateTime.Now.ToString("dd/MM/yyyy HH:mm"), false);

        AddDivider(doc);

        // Hướng dẫn vấn đáp
        AddHeading1(doc, "HƯỚNG DẪN TRẢ LỜI VẤN ĐÁP KIẾN TRÚC 3 LỚP (3-TIER)");
        AddCalloutBox(doc, 
            "QUY TẮC LUỒNG DỮ LIỆU ĐỘC QUYỀN TRONG KIẾN TRÚC 3 LỚP:\n" +
            "1. Tầng Giao Diện (GUI): Chỉ nhận tương tác người dùng, hiển thị dữ liệu lên DataGridView/TextBox/ComboBox. TUYỆT ĐỐI không gọi SQL và không xử lý tính toán nghiệp vụ phức tạp. Gọi sang BUS.\n" +
            "2. Tầng Nghiệp Vụ (BUS): Kiểm tra tính hợp lệ dữ liệu (Validate), kiểm tra ràng buộc kinh doanh (tồn kho, trạng thái đơn, chiết khấu...), mã hóa mật khẩu, tính toán tổng tiền, và phân quyền. Gọi sang DAO.\n" +
            "3. Tầng Truy Xuất Dữ Liệu (DAO): Tương tác trực tiếp với SQL Server qua SqlConnection, SqlCommand, SqlDataReader, ExecuteNonQuery... Không chứa code giao diện. Trả DTO/DataTable/bool về cho BUS.");

        // PHẦN 1: SÁCH
        AddHeading1(doc, "PHẦN 1: QUẢN LÝ SÁCH (BOOKS) - CRUD 3 TẦNG");
        AddParagraph(doc, "Phạm vi chấm: Thêm sách mới, Sửa thông tin sách, Xóa / Ẩn sách (Soft-delete), Tra cứu và Lọc danh mục sách theo từ khóa/thể loại/giá.");
        
        AddHeading2(doc, "1.1. Tầng Giao diện (GUI) - Apps/Management/GUI/Forms/BooksPageForm.GUI.cs");
        AddExplanation(doc, "Sự kiện người dùng click Thêm, Sửa, Xóa và Tìm kiếm sách:");
        AddCodeBlock(doc, @"// 1. Tải danh sách sách lên Grid
private void ReloadData()
{
    var keyword = _txtSearch.Text?.Trim();
    var books = _bookService.SearchBooks(keyword, _selectedCategoryId, _selectedStatus);
    _gridBooks.DataSource = books;
}

// 2. Thêm mới sách
private void BtnAdd_Click(object? sender, EventArgs e)
{
    var book = new BookDTO
    {
        Title = _txtTitle.Text.Trim(),
        AuthorId = (int)_cboAuthor.SelectedValue,
        CategoryId = (int)_cboCategory.SelectedValue,
        Price = _numPrice.Value,
        StockQuantity = (int)_numStock.Value,
        IsActive = true
    };
    
    var result = _bookService.CreateBook(book);
    if (result.Success)
    {
        MessageBox.Show(""Thêm sách thành công!"", ""Thông báo"", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ReloadData();
    }
    else
    {
        MessageBox.Show(result.ErrorMessage, ""Lỗi"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

// 3. Sửa thông tin sách
private void BtnUpdate_Click(object? sender, EventArgs e)
{
    if (_selectedBookId <= 0) return;
    var book = new BookDTO
    {
        BookId = _selectedBookId,
        Title = _txtTitle.Text.Trim(),
        AuthorId = (int)_cboAuthor.SelectedValue,
        CategoryId = (int)_cboCategory.SelectedValue,
        Price = _numPrice.Value,
        StockQuantity = (int)_numStock.Value
    };
    var result = _bookService.UpdateBook(book);
    if (result.Success)
    {
        MessageBox.Show(""Cập nhật thông tin sách thành công!"");
        ReloadData();
    }
    else MessageBox.Show(result.ErrorMessage);
}

// 4. Xóa / Vô hiệu hóa sách
private void BtnDelete_Click(object? sender, EventArgs e)
{
    if (_selectedBookId <= 0) return;
    if (MessageBox.Show(""Bạn có chắc chắn muốn xóa/ngưng kinh doanh sách này?"", ""Xác nhận"", MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        var result = _bookService.DeactivateBook(_selectedBookId);
        if (result.Success) ReloadData();
        else MessageBox.Show(result.ErrorMessage);
    }
}");

        AddHeading2(doc, "1.2. Tầng Nghiệp vụ (BUS) - Server/BUS/Services/AdminBookService.BUS.cs");
        AddExplanation(doc, "Xử lý kiểm tra dữ liệu đầu vào (Validation) trước khi ghi dữ liệu xuống cơ sở dữ liệu:");
        AddCodeBlock(doc, @"public BusinessResult CreateBook(BookDTO book)
{
    if (string.IsNullOrWhiteSpace(book.Title))
        return BusinessResult.Fail(""Tựa sách không được để trống."");
    if (book.Price < 0)
        return BusinessResult.Fail(""Giá bán không thể là số âm."");
    if (book.StockQuantity < 0)
        return BusinessResult.Fail(""Số lượng tồn kho không thể âm."");
        
    bool exists = _catalogDao.ExistsBookByTitle(book.Title);
    if (exists)
        return BusinessResult.Fail(""Tựa sách này đã tồn tại trong danh mục."");

    int newId = _catalogDao.InsertBook(book);
    if (newId > 0)
    {
        _auditLogsDao.LogAction(""Books"", newId, ""CREATE"", $""Tạo mới sách {book.Title}"");
        return BusinessResult.Ok(newId);
    }
    return BusinessResult.Fail(""Lỗi khi lưu sách vào CSDL."");
}

public BusinessResult UpdateBook(BookDTO book)
{
    if (book.BookId <= 0) return BusinessResult.Fail(""ID sách không hợp lệ."");
    if (string.IsNullOrWhiteSpace(book.Title)) return BusinessResult.Fail(""Tên sách không được rỗng."");
    
    bool updated = _catalogDao.UpdateBook(book);
    return updated ? BusinessResult.Ok() : BusinessResult.Fail(""Không tìm thấy sách để cập nhật."");
}

public BusinessResult DeactivateBook(int bookId)
{
    // Kiểm tra ràng buộc: Nếu sách đang có trong đơn hàng đang xử lý thì không cho xóa cứng, chuyển sang ẩn
    bool hasPendingOrders = _orderDao.HasPendingOrdersWithBook(bookId);
    if (hasPendingOrders)
    {
        // Chuyển sang ẩn kinh doanh
        _catalogDao.SetBookActiveStatus(bookId, false);
        return BusinessResult.Ok(""Sách đang có đơn hàng liên quan nên hệ thống đã chuyển sang trạng thái Ẩn kinh doanh."");
    }
    _catalogDao.DeleteBook(bookId);
    return BusinessResult.Ok(""Đã xóa sách thành công."");
}");

        AddHeading2(doc, "1.3. Tầng Truy xuất CSDL (DAO) - Server/DAO/Repositories/CatalogDao.DAO.cs");
        AddExplanation(doc, "Thực thi các câu lệnh SQL INSERT, UPDATE, DELETE, SELECT tương ứng:");
        AddCodeBlock(doc, @"public int InsertBook(BookDTO book)
{
    const string sql = @""
        INSERT INTO Books (Title, AuthorId, CategoryId, Price, StockQuantity, IsActive, CreatedAt)
        VALUES (@Title, @AuthorId, @CategoryId, @Price, @StockQuantity, @IsActive, GETDATE());
        SELECT CAST(SCOPE_IDENTITY() AS INT);"";
        
    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@Title"", book.Title);
    cmd.Parameters.AddWithValue(""@AuthorId"", book.AuthorId);
    cmd.Parameters.AddWithValue(""@CategoryId"", book.CategoryId);
    cmd.Parameters.AddWithValue(""@Price"", book.Price);
    cmd.Parameters.AddWithValue(""@StockQuantity"", book.StockQuantity);
    cmd.Parameters.AddWithValue(""@IsActive"", book.IsActive);
    
    conn.Open();
    return (int)cmd.ExecuteScalar();
}

public bool UpdateBook(BookDTO book)
{
    const string sql = @""
        UPDATE Books 
        SET Title = @Title, AuthorId = @AuthorId, CategoryId = @CategoryId,
            Price = @Price, StockQuantity = @StockQuantity, UpdatedAt = GETDATE()
        WHERE BookId = @BookId"";
        
    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@BookId"", book.BookId);
    cmd.Parameters.AddWithValue(""@Title"", book.Title);
    cmd.Parameters.AddWithValue(""@AuthorId"", book.AuthorId);
    cmd.Parameters.AddWithValue(""@CategoryId"", book.CategoryId);
    cmd.Parameters.AddWithValue(""@Price"", book.Price);
    cmd.Parameters.AddWithValue(""@StockQuantity"", book.StockQuantity);
    
    conn.Open();
    return cmd.ExecuteNonQuery() > 0;
}

public bool DeleteBook(int bookId)
{
    const string sql = ""DELETE FROM Books WHERE BookId = @BookId"";
    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@BookId"", bookId);
    conn.Open();
    return cmd.ExecuteNonQuery() > 0;
}");

        // PHẦN 2: KHÁCH HÀNG
        AddHeading1(doc, "PHẦN 2: QUẢN LÝ KHÁCH HÀNG (CUSTOMERS) - CRUD 3 TẦNG");
        AddParagraph(doc, "Phạm vi chấm: Hiển thị danh sách khách hàng, Thêm khách hàng, Chỉnh sửa thông tin liên hệ, Khóa / Mở khóa tài khoản khách hàng, Tra cứu lịch sử mua hàng.");

        AddHeading2(doc, "2.1. Tầng Giao diện (GUI) - Apps/Management/GUI/Forms/CustomersPageForm.GUI.cs");
        AddCodeBlock(doc, @"private void BtnSaveCustomer_Click(object? sender, EventArgs e)
{
    var customer = new CustomerDTO
    {
        CustomerId = _selectedCustomerId,
        FullName = _txtFullName.Text.Trim(),
        Phone = _txtPhone.Text.Trim(),
        Email = _txtEmail.Text.Trim(),
        Address = _txtAddress.Text.Trim()
    };
    
    var result = _selectedCustomerId == 0 
        ? _recordsService.CreateCustomer(customer)
        : _recordsService.UpdateCustomer(customer);
        
    if (result.Success)
    {
        MessageBox.Show(""Lưu thông tin khách hàng thành công!"");
        LoadCustomers();
    }
    else
    {
        MessageBox.Show(result.ErrorMessage, ""Lỗi"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

private void BtnToggleStatus_Click(object? sender, EventArgs e)
{
    if (_selectedCustomerId <= 0) return;
    bool newStatus = !_currentCustomerIsActive;
    var result = _recordsService.SetCustomerStatus(_selectedCustomerId, newStatus);
    if (result.Success)
    {
        MessageBox.Show(newStatus ? ""Đã kích hoạt tài khoản!"" : ""Đã khóa tài khoản khách hàng!"");
        LoadCustomers();
    }
}");

        AddHeading2(doc, "2.2. Tầng Nghiệp vụ (BUS) - Server/BUS/Services/AdminRecordsService.BUS.cs");
        AddCodeBlock(doc, @"public BusinessResult CreateCustomer(CustomerDTO customer)
{
    if (string.IsNullOrWhiteSpace(customer.FullName))
        return BusinessResult.Fail(""Họ tên khách hàng không được để trống."");
    if (string.IsNullOrWhiteSpace(customer.Phone) || customer.Phone.Length < 10)
        return BusinessResult.Fail(""Số điện thoại không hợp lệ (tối thiểu 10 chữ số)."");
        
    if (_userDao.ExistsPhone(customer.Phone, excludeUserId: 0))
        return BusinessResult.Fail(""Số điện thoại này đã được đăng ký bởi khách hàng khác."");

    int id = _userDao.InsertCustomer(customer);
    return id > 0 ? BusinessResult.Ok(id) : BusinessResult.Fail(""Không thể lưu khách hàng."");
}

public BusinessResult UpdateCustomer(CustomerDTO customer)
{
    if (customer.CustomerId <= 0) return BusinessResult.Fail(""Mã khách hàng không hợp lệ."");
    if (_userDao.ExistsPhone(customer.Phone, excludeUserId: customer.CustomerId))
        return BusinessResult.Fail(""Số điện thoại này đã bị trùng với khách hàng khác."");

    bool ok = _userDao.UpdateCustomer(customer);
    return ok ? BusinessResult.Ok() : BusinessResult.Fail(""Không tìm thấy khách hàng cần sửa."");
}

public BusinessResult SetCustomerStatus(int customerId, bool isActive)
{
    bool ok = _userDao.UpdateUserStatus(customerId, isActive);
    return ok ? BusinessResult.Ok() : BusinessResult.Fail(""Không thể cập nhật trạng thái."");
}");

        AddHeading2(doc, "2.3. Tầng Truy xuất CSDL (DAO) - Server/DAO/Repositories/UserDao.DAO.cs");
        AddCodeBlock(doc, @"public int InsertCustomer(CustomerDTO customer)
{
    const string sql = @""
        INSERT INTO Users (Username, FullName, Email, PhoneNumber, Address, Role, IsActive, CreatedAt)
        VALUES (@Phone, @FullName, @Email, @Phone, @Address, 'Customer', 1, GETDATE());
        SELECT CAST(SCOPE_IDENTITY() AS INT);"";
        
    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@FullName"", customer.FullName);
    cmd.Parameters.AddWithValue(""@Email"", (object?)customer.Email ?? DBNull.Value);
    cmd.Parameters.AddWithValue(""@Phone"", customer.Phone);
    cmd.Parameters.AddWithValue(""@Address"", (object?)customer.Address ?? DBNull.Value);
    
    conn.Open();
    return (int)cmd.ExecuteScalar();
}

public bool UpdateCustomer(CustomerDTO customer)
{
    const string sql = @""
        UPDATE Users 
        SET FullName = @FullName, Email = @Email, PhoneNumber = @Phone, Address = @Address
        WHERE UserId = @UserId AND Role = 'Customer'"";
        
    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@UserId"", customer.CustomerId);
    cmd.Parameters.AddWithValue(""@FullName"", customer.FullName);
    cmd.Parameters.AddWithValue(""@Email"", (object?)customer.Email ?? DBNull.Value);
    cmd.Parameters.AddWithValue(""@Phone"", customer.Phone);
    cmd.Parameters.AddWithValue(""@Address"", (object?)customer.Address ?? DBNull.Value);
    
    conn.Open();
    return cmd.ExecuteNonQuery() > 0;
}");

        // PHẦN 3: ĐƠN HÀNG & HÓA ĐƠN
        AddHeading1(doc, "PHẦN 3: QUẢN LÝ ĐƠN HÀNG & BÁN HÀNG (ORDERS) - CRUD 3 TẦNG");
        AddParagraph(doc, "Phạm vi chấm: Tạo đơn hàng tại quầy (POS), Lưu chi tiết đơn hàng (OrderItems), Trừ kho tự động, Cập nhật trạng thái đơn (Completed, Cancelled), In hóa đơn và Ràng buộc chống gian lận.");

        AddHeading2(doc, "3.1. Tầng Giao diện (GUI) - Apps/Management/GUI/Forms/OrderEditorForm.GUI.cs & OrdersPageForm.GUI.cs");
        AddExplanation(doc, "Tạo đơn hàng, thêm các dòng sách vào giỏ và gửi lệnh lưu:");
        AddCodeBlock(doc, @"private void BtnCreateOrder_Click(object? sender, EventArgs e)
{
    if (_cartItems.Count == 0)
    {
        MessageBox.Show(""Giỏ hàng đang trống! Vui lòng chọn ít nhất 1 quyển sách."", ""Cảnh báo"");
        return;
    }

    var order = new CreateOrderRequest
    {
        CustomerId = _selectedCustomerId,
        EmployeeId = CurrentUserSession.UserId,
        PaymentMethod = _cboPaymentMethod.Text, // Tiền mặt / Chuyển khoản
        Items = _cartItems.Select(item => new OrderItemRequest
        {
            BookId = item.BookId,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            DiscountPercent = item.DiscountPercent
        }).ToList()
    };

    var result = _orderService.CreateOrder(order);
    if (result.Success)
    {
        MessageBox.Show($""Tạo đơn hàng #{result.Data} thành công!"", ""Thông báo"");
        this.Close();
    }
    else
    {
        MessageBox.Show(result.ErrorMessage, ""Lỗi tạo đơn"", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

// Cập nhật trạng thái đơn hoặc Hủy đơn với ràng buộc nghiêm ngặt
private void BtnCancelOrder_Click(object? sender, EventArgs e)
{
    var selectedOrder = GetSelectedOrder();
    if (selectedOrder == null) return;
    
    // Ràng buộc GUI: Không cho phép hủy đơn đã hoàn tất hoặc đã thanh toán
    if (selectedOrder.OrderStatus == ""Completed"" || selectedOrder.PaymentStatus == ""Paid"")
    {
        MessageBox.Show(""Hóa đơn đã hoàn tất hoặc đã thu tiền không thể hủy!"", ""Từ chối"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    var result = _orderService.CancelOrder(selectedOrder.OrderId, ""Khách yêu cầu hủy"");
    if (result.Success)
    {
        MessageBox.Show(""Đã hủy đơn hàng và hoàn trả tồn kho!"");
        LoadOrders();
    }
}");

        AddHeading2(doc, "3.2. Tầng Nghiệp vụ (BUS) - Server/BUS/Services/AdminOrderService.BUS.cs");
        AddExplanation(doc, "Quản lý Transaction nghiệp vụ: Kiểm tra tồn kho từng cuốn sách, tính chiết khấu voucher/khuyến mãi, gọi DAO tạo Order và OrderItems, trừ tồn kho và ghi log:");
        AddCodeBlock(doc, @"public BusinessResult<int> CreateOrder(CreateOrderRequest request)
{
    if (request.Items == null || request.Items.Count == 0)
        return BusinessResult<int>.Fail(""Đơn hàng phải có ít nhất một sản phẩm."");

    // 1. Kiểm tra tồn kho của từng sách
    foreach (var item in request.Items)
    {
        int availableStock = _catalogDao.GetStockQuantity(item.BookId);
        if (availableStock < item.Quantity)
        {
            string title = _catalogDao.GetBookTitle(item.BookId);
            return BusinessResult<int>.Fail($""Sách '{title}' không đủ tồn kho (còn {availableStock}, yêu cầu {item.Quantity})."");
        }
    }

    // 2. Tính toán tổng tiền, chiết khấu
    decimal subTotal = request.Items.Sum(x => x.Quantity * x.UnitPrice * (1 - x.DiscountPercent / 100m));
    decimal discountAmount = 0;
    if (!string.IsNullOrEmpty(request.VoucherCode))
    {
        var voucherVal = _voucherService.ValidateAndCalculateDiscount(request.VoucherCode, subTotal);
        if (voucherVal.IsValid) discountAmount = voucherVal.DiscountAmount;
    }
    decimal finalTotal = Math.Max(0, subTotal - discountAmount);

    // 3. Thực thi lưu xuống DB qua Transaction trong DAO
    int orderId = _orderDao.CreateOrderWithItems(request, subTotal, discountAmount, finalTotal);
    if (orderId > 0)
    {
        // 4. Trừ tồn kho tương ứng
        foreach (var item in request.Items)
        {
            _inventoryDao.DeductStock(item.BookId, item.Quantity, $""Bán theo đơn #{orderId}"");
        }
        return BusinessResult<int>.Ok(orderId);
    }
    return BusinessResult<int>.Fail(""Không thể ghi dữ liệu hóa đơn."");
}

public BusinessResult CancelOrder(int orderId, string reason)
{
    var order = _orderDao.GetOrderById(orderId);
    if (order == null) return BusinessResult.Fail(""Không tìm thấy đơn hàng."");
    if (order.OrderStatus == ""Completed"")
        return BusinessResult.Fail(""Không thể hủy đơn hàng đã hoàn tất giao dịch."");

    bool cancelled = _orderDao.UpdateOrderStatus(orderId, ""Cancelled"", reason);
    if (cancelled)
    {
        // Hoàn trả tồn kho sách
        var items = _orderDao.GetOrderItems(orderId);
        foreach (var item in items)
        {
            _inventoryDao.AddStock(item.BookId, item.Quantity, $""Hoàn tồn do hủy đơn #{orderId}"");
        }
        return BusinessResult.Ok();
    }
    return BusinessResult.Fail(""Lỗi khi cập nhật trạng thái đơn."");
}");

        AddHeading2(doc, "3.3. Tầng Truy xuất CSDL (DAO) - Server/DAO/Repositories/OrderDao.DAO.cs");
        AddExplanation(doc, "Sử dụng SqlTransaction để đảm bảo tính toàn vẹn ACID khi tạo Order và OrderItems:");
        AddCodeBlock(doc, @"public int CreateOrderWithItems(CreateOrderRequest req, decimal subTotal, decimal discount, decimal finalTotal)
{
    using var conn = DatabaseHelper.GetConnection();
    conn.Open();
    using var trans = conn.BeginTransaction();
    try
    {
        const string insertOrderSql = @""
            INSERT INTO Orders (CustomerId, EmployeeId, SubTotal, DiscountAmount, TotalAmount, PaymentMethod, PaymentStatus, OrderStatus, CreatedAt)
            VALUES (@CustomerId, @EmployeeId, @SubTotal, @DiscountAmount, @TotalAmount, @PaymentMethod, 'Paid', 'Completed', GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);"";

        using var cmdOrder = new SqlCommand(insertOrderSql, conn, trans);
        cmdOrder.Parameters.AddWithValue(""@CustomerId"", req.CustomerId);
        cmdOrder.Parameters.AddWithValue(""@EmployeeId"", req.EmployeeId);
        cmdOrder.Parameters.AddWithValue(""@SubTotal"", subTotal);
        cmdOrder.Parameters.AddWithValue(""@DiscountAmount"", discount);
        cmdOrder.Parameters.AddWithValue(""@TotalAmount"", finalTotal);
        cmdOrder.Parameters.AddWithValue(""@PaymentMethod"", req.PaymentMethod);

        int orderId = (int)cmdOrder.ExecuteScalar();

        const string insertItemSql = @""
            INSERT INTO OrderItems (OrderId, BookId, Quantity, UnitPrice, DiscountPercent, LineTotal)
            VALUES (@OrderId, @BookId, @Quantity, @UnitPrice, @DiscountPercent, @LineTotal);"";

        foreach (var item in req.Items)
        {
            using var cmdItem = new SqlCommand(insertItemSql, conn, trans);
            cmdItem.Parameters.AddWithValue(""@OrderId"", orderId);
            cmdItem.Parameters.AddWithValue(""@BookId"", item.BookId);
            cmdItem.Parameters.AddWithValue(""@Quantity"", item.Quantity);
            cmdItem.Parameters.AddWithValue(""@UnitPrice"", item.UnitPrice);
            cmdItem.Parameters.AddWithValue(""@DiscountPercent"", item.DiscountPercent);
            cmdItem.Parameters.AddWithValue(""@LineTotal"", item.Quantity * item.UnitPrice * (1 - item.DiscountPercent / 100m));
            cmdItem.ExecuteNonQuery();
        }

        trans.Commit();
        return orderId;
    }
    catch
    {
        trans.Rollback();
        throw;
    }
}");

        // PHẦN 4: KHUYẾN MÃI & VOUCHER
        AddHeading1(doc, "PHẦN 4: QUẢN LÝ KHUYẾN MÃI & VOUCHERS - CRUD 3 TẦNG");
        AddParagraph(doc, "Phạm vi chấm: Tạo mới chiến dịch khuyến mãi / mã voucher, Thiết lập % giảm hoặc số tiền cố định, Thời gian áp dụng (Start/End Date), Giới hạn số lượt dùng và Kích hoạt / Ngưng hiệu lực.");

        AddHeading2(doc, "4.1. Tầng Giao diện (GUI) - Apps/Management/GUI/Forms/VouchersPageForm.GUI.cs");
        AddCodeBlock(doc, @"private void BtnAddVoucher_Click(object? sender, EventArgs e)
{
    var voucher = new VoucherDTO
    {
        VoucherCode = _txtCode.Text.Trim().ToUpper(),
        DiscountType = _cboType.Text, // Percentage hoặc FixedAmount
        DiscountValue = _numValue.Value,
        MinOrderAmount = _numMinOrder.Value,
        UsageLimit = (int)_numUsageLimit.Value,
        StartDate = _dtpStart.Value,
        EndDate = _dtpEnd.Value,
        IsActive = true
    };

    var result = _voucherService.CreateVoucher(voucher);
    if (result.Success)
    {
        MessageBox.Show(""Tạo mã giảm giá thành công!"");
        LoadVouchers();
    }
    else
    {
        MessageBox.Show(result.ErrorMessage, ""Lỗi dữ liệu"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}");

        AddHeading2(doc, "4.2. Tầng Nghiệp vụ (BUS) - Server/BUS/Services/AdminVoucherService.BUS.cs");
        AddCodeBlock(doc, @"public BusinessResult CreateVoucher(VoucherDTO voucher)
{
    if (string.IsNullOrWhiteSpace(voucher.VoucherCode))
        return BusinessResult.Fail(""Mã voucher không được để trống."");
    if (voucher.StartDate >= voucher.EndDate)
        return BusinessResult.Fail(""Ngày bắt đầu phải trước ngày kết thúc."");
    if (voucher.DiscountValue <= 0)
        return BusinessResult.Fail(""Giá trị giảm phải lớn hơn 0."");
    if (voucher.DiscountType == ""Percentage"" && voucher.DiscountValue > 100)
        return BusinessResult.Fail(""Phần trăm giảm giá không thể vượt quá 100%."");

    if (_promotionDao.ExistsVoucherCode(voucher.VoucherCode))
        return BusinessResult.Fail(""Mã voucher này đã tồn tại."");

    int id = _promotionDao.InsertVoucher(voucher);
    return id > 0 ? BusinessResult.Ok(id) : BusinessResult.Fail(""Lỗi lưu voucher."");
}");

        AddHeading2(doc, "4.3. Tầng Truy xuất CSDL (DAO) - Server/DAO/Repositories/PromotionDao.DAO.cs");
        AddCodeBlock(doc, @"public int InsertVoucher(VoucherDTO v)
{
    const string sql = @""
        INSERT INTO Vouchers (VoucherCode, DiscountType, DiscountValue, MinOrderAmount, UsageLimit, UsedCount, StartDate, EndDate, IsActive)
        VALUES (@Code, @Type, @Value, @MinOrder, @Limit, 0, @StartDate, @EndDate, 1);
        SELECT CAST(SCOPE_IDENTITY() AS INT);"";

    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@Code"", v.VoucherCode);
    cmd.Parameters.AddWithValue(""@Type"", v.DiscountType);
    cmd.Parameters.AddWithValue(""@Value"", v.DiscountValue);
    cmd.Parameters.AddWithValue(""@MinOrder"", v.MinOrderAmount);
    cmd.Parameters.AddWithValue(""@Limit"", v.UsageLimit);
    cmd.Parameters.AddWithValue(""@StartDate"", v.StartDate);
    cmd.Parameters.AddWithValue(""@EndDate"", v.EndDate);

    conn.Open();
    return (int)cmd.ExecuteScalar();
}");

        // PHẦN 5: NHÂN VIÊN & PHÂN QUYỀN
        AddHeading1(doc, "PHẦN 5: QUẢN LÝ NHÂN VIÊN & TÀI KHOẢN (EMPLOYEES) - CRUD 3 TẦNG");
        AddParagraph(doc, "Phạm vi chấm: Thêm tài khoản nhân viên, Băm mật khẩu an toàn (SHA-256 / PBKDF2), Phân vai trò (Admin, Staff, Manager), Khóa tài khoản nghỉ việc.");

        AddHeading2(doc, "5.1. Tầng Giao diện (GUI) - Apps/Management/GUI/Forms/EmployeesPageForm.GUI.cs");
        AddCodeBlock(doc, @"private void BtnCreateEmployee_Click(object? sender, EventArgs e)
{
    var emp = new EmployeeCreateRequest
    {
        Username = _txtUsername.Text.Trim(),
        Password = _txtPassword.Text,
        FullName = _txtFullName.Text.Trim(),
        Role = _cboRole.Text, // Admin, Staff, Manager
        PhoneNumber = _txtPhone.Text.Trim(),
        Email = _txtEmail.Text.Trim()
    };

    var result = _recordsService.CreateEmployee(emp);
    if (result.Success)
    {
        MessageBox.Show(""Tạo tài khoản nhân viên thành công!"");
        LoadEmployees();
    }
    else
    {
        MessageBox.Show(result.ErrorMessage, ""Lỗi"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}");

        AddHeading2(doc, "5.2. Tầng Nghiệp vụ (BUS) - Server/BUS/Services/AdminRecordsService.BUS.cs");
        AddCodeBlock(doc, @"public BusinessResult CreateEmployee(EmployeeCreateRequest req)
{
    if (string.IsNullOrWhiteSpace(req.Username) || req.Username.Length < 4)
        return BusinessResult.Fail(""Tên đăng nhập tối thiểu 4 ký tự."");
    if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 8)
        return BusinessResult.Fail(""Mật khẩu phải tối thiểu 8 ký tự."");
    if (_userDao.ExistsUsername(req.Username))
        return BusinessResult.Fail(""Tên đăng nhập đã được sử dụng."");

    // Băm mật khẩu trước khi đưa xuống DAO
    string passwordHash = PasswordHashingService.HashPassword(req.Password);

    var user = new UserDTO
    {
        Username = req.Username,
        PasswordHash = passwordHash,
        FullName = req.FullName,
        Role = req.Role,
        PhoneNumber = req.PhoneNumber,
        Email = req.Email,
        IsActive = true
    };

    int id = _userDao.InsertUser(user);
    return id > 0 ? BusinessResult.Ok(id) : BusinessResult.Fail(""Không thể tạo nhân viên."");
}");

        AddHeading2(doc, "5.3. Tầng Truy xuất CSDL (DAO) - Server/DAO/Repositories/UserDao.DAO.cs");
        AddCodeBlock(doc, @"public int InsertUser(UserDTO u)
{
    const string sql = @""
        INSERT INTO Users (Username, PasswordHash, FullName, Role, PhoneNumber, Email, IsActive, CreatedAt)
        VALUES (@Username, @PasswordHash, @FullName, @Role, @Phone, @Email, 1, GETDATE());
        SELECT CAST(SCOPE_IDENTITY() AS INT);"";

    using var conn = DatabaseHelper.GetConnection();
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue(""@Username"", u.Username);
    cmd.Parameters.AddWithValue(""@PasswordHash"", u.PasswordHash);
    cmd.Parameters.AddWithValue(""@FullName"", u.FullName);
    cmd.Parameters.AddWithValue(""@Role"", u.Role);
    cmd.Parameters.AddWithValue(""@Phone"", (object?)u.PhoneNumber ?? DBNull.Value);
    cmd.Parameters.AddWithValue(""@Email"", (object?)u.Email ?? DBNull.Value);

    conn.Open();
    return (int)cmd.ExecuteScalar();
}");

        // Tổng kết câu hỏi vấn đáp
        AddHeading1(doc, "CÂU HỎI VẤN ĐÁP THƯỜNG GẶP KHI CHẤM BÀI GÓI 50%");
        AddQA(doc, 
            "Câu hỏi 1: Tại sao tầng GUI không được viết câu lệnh SQL trực tiếp?", 
            "Trả lời: Nếu GUI viết SQL trực tiếp, vi phạm nguyên tắc 'Single Responsibility' và bảo mật (dễ bị SQL Injection). Khi thay đổi cấu trúc bảng CSDL hoặc chuyển từ SQL Server sang MySQL/PostgreSQL, ta phải sửa lại toàn bộ giao diện. Kiến trúc 3 lớp giúp GUI độc lập với CSDL; GUI chỉ gọi BUS, BUS gọi DAO, DAO mới biết về SQL.");

        AddQA(doc, 
            "Câu hỏi 2: Nghiệp vụ trừ tồn kho và tạo hóa đơn nằm ở tầng nào?", 
            "Trả lời: Nghiệp vụ kiểm tra tồn kho (đủ/thiếu) và quyết định trừ kho nằm ở tầng BUS (AdminOrderService). Việc thực thi các câu lệnh SQL INSERT Orders và UPDATE Books StockQuantity trong 1 SqlTransaction an toàn thì được DAO (OrderDao) chịu trách nhiệm thi hành.");

        AddQA(doc, 
            "Câu hỏi 3: Dữ liệu được trung chuyển giữa các tầng như thế nào?", 
            "Trả lời: Dữ liệu được đóng gói thành các đối tượng DTO (Data Transfer Object) như BookDTO, CustomerDTO, VoucherDTO. DAO đọc SqlDataReader và map thành DTO trả về cho BUS; BUS xử lý logic và trả DTO/BusinessResult về cho GUI hiển thị.");

        // Đảm bảo thư mục cha tồn tại
        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Lưu file
        using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        doc.Write(fs);
    }

    private static void AddHeading1(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 350;
        p.SpacingAfter = 100;
        var r = p.CreateRun();
        r.IsBold = true;
        r.FontSize = 16;
        r.FontFamily = "Segoe UI";
        r.SetColor("1E40AF"); // Blue 800
        r.SetText(text);
    }

    private static void AddHeading2(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 200;
        p.SpacingAfter = 60;
        var r = p.CreateRun();
        r.IsBold = true;
        r.FontSize = 12.5;
        r.FontFamily = "Segoe UI";
        r.SetColor("0F766E"); // Teal 700
        r.SetText(text);
    }

    private static void AddParagraph(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingAfter = 80;
        var r = p.CreateRun();
        r.FontSize = 11;
        r.FontFamily = "Segoe UI";
        r.SetColor("1F2937");
        r.SetText(text);
    }

    private static void AddExplanation(XWPFDocument doc, string text)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 40;
        p.SpacingAfter = 40;
        var r = p.CreateRun();
        r.IsItalic = true;
        r.FontSize = 10.5;
        r.FontFamily = "Segoe UI";
        r.SetColor("374151");
        r.SetText(text);
    }

    private static void AddDivider(XWPFDocument doc)
    {
        var p = doc.CreateParagraph();
        p.SpacingBefore = 100;
        p.SpacingAfter = 100;
        var r = p.CreateRun();
        r.SetColor("D1D5DB");
        r.SetText("_________________________________________________________________________________");
    }

    private static void AddCalloutBox(XWPFDocument doc, string content)
    {
        var table = doc.CreateTable(1, 1);
        table.Width = 5000;
        var cell = table.Rows[0].GetTableCells()[0];
        cell.SetColor("F0FDF4"); // light green
        
        var p = cell.Paragraphs[0];
        p.SpacingBefore = 60;
        p.SpacingAfter = 60;
        var lines = content.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            var r = p.CreateRun();
            r.FontSize = 10.5;
            r.FontFamily = "Segoe UI";
            r.SetColor("166534");
            if (i == 0) r.IsBold = true;
            r.SetText(lines[i]);
            if (i < lines.Length - 1) r.AddBreak();
        }
    }

    private static void AddQA(XWPFDocument doc, string question, string answer)
    {
        var pQ = doc.CreateParagraph();
        pQ.SpacingBefore = 150;
        pQ.SpacingAfter = 40;
        var rQ = pQ.CreateRun();
        rQ.IsBold = true;
        rQ.FontSize = 11.5;
        rQ.FontFamily = "Segoe UI";
        rQ.SetColor("9A3412"); // Amber/Rust
        rQ.SetText(question);

        var pA = doc.CreateParagraph();
        pA.SpacingAfter = 120;
        var rA = pA.CreateRun();
        rA.FontSize = 10.5;
        rA.FontFamily = "Segoe UI";
        rA.SetColor("1F2937");
        rA.SetText(answer);
    }

    private static void AddCodeBlock(XWPFDocument doc, string code)
    {
        var table = doc.CreateTable(1, 1);
        table.Width = 5000;
        var cell = table.Rows[0].GetTableCells()[0];
        cell.SetColor("F8FAFC"); // Slate 50
        
        var p = cell.Paragraphs[0];
        p.SpacingBefore = 60;
        p.SpacingAfter = 60;
        
        var lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        for (int i = 0; i < lines.Length; i++)
        {
            var r = p.CreateRun();
            r.FontFamily = "Consolas";
            r.FontSize = 9.5;
            r.SetColor("0F172A");
            r.SetText(lines[i]);
            if (i < lines.Length - 1) r.AddBreak();
        }
    }

    private static void SetTableCell(XWPFTable table, int row, int col, string text, bool bold)
    {
        var cell = table.Rows[row].GetTableCells()[col];
        var p = cell.Paragraphs[0];
        p.SpacingBefore = 30;
        p.SpacingAfter = 30;
        var r = p.CreateRun();
        r.FontFamily = "Segoe UI";
        r.FontSize = 10.5;
        r.IsBold = bold;
        r.SetColor(bold ? "1E3A8A" : "374151");
        r.SetText(text);
    }
}
