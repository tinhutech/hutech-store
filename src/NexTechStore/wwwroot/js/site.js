// Hutech Store - jQuery + Ajax theo chương trình môn học.
(function () {
    "use strict";
    var token = $('input[name="__RequestVerificationToken"]').first().val();
    function money(v) { return Number(v || 0).toLocaleString("vi-VN") + "đ"; }
    function toast(message) {
        var $t = $("#toast");
        $t.text(message).removeClass("d-none");
        clearTimeout(window.__toastTimer);
        window.__toastTimer = setTimeout(function () { $t.addClass("d-none"); }, 3200);
    }
    window.HutechStore = { money: money, toast: toast, token: token };
    // Thoát ký tự khi đưa dữ liệu máy chủ vào thuộc tính HTML.
    function esc(value) {
        return String(value == null ? "" : value)
            .replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;").replace(/'/g, "&#39;");
    }

    // Thêm vào giỏ bằng Ajax.
    $(document).on("click", ".add-to-cart", function () {
        var id = $(this).data("id");
        var qty = parseInt($(this).data("qty") || $("#detailQty").val() || "1", 10);
        $.ajax({
            url: "/Cart/Add", method: "POST",
            data: { productId: id, quantity: qty, __RequestVerificationToken: token },
            success: function (res) { $("#cartBadge").text(res.cartCount); toast(res.message); },
            error: function (xhr) { toast((xhr.responseJSON && xhr.responseJSON.message) || "Không thêm được vào giỏ hàng."); }
        });
    });

    // Thêm combo vào giỏ bằng Ajax.
    $(document).on("click", ".add-combo-to-cart", function () {
        var id = $(this).data("id");
        var qty = parseInt($("#comboQty").val() || "1", 10);
        $.ajax({
            url: "/Cart/AddCombo", method: "POST",
            data: { comboId: id, quantity: qty, __RequestVerificationToken: token },
            success: function (res) { $("#cartBadge").text(res.cartCount); toast(res.message); },
            error: function (xhr) { toast((xhr.responseJSON && xhr.responseJSON.message) || "Không thêm được combo vào giỏ hàng."); }
        });
    });

    // Xem trước ảnh tải lên trong quản trị trước khi lưu.
    $(document).on("change", ".image-upload-input", function () {
        var file = this.files && this.files[0];
        var previewId = $(this).data("preview");
        if (!file || !previewId) return;
        var reader = new FileReader();
        reader.onload = function (e) { $("#" + previewId).attr("src", e.target.result); };
        reader.readAsDataURL(file);
    });

    // Gợi ý tìm kiếm khi đang gõ, gọi RESTful API.
    var suggestTimer;
    $("#searchInput").on("input", function () {
        var q = $(this).val().trim();
        clearTimeout(suggestTimer);
        if (q.length < 2) { $("#searchSuggest").addClass("d-none").empty(); return; }
        suggestTimer = setTimeout(function () {
            $.getJSON("/api/products/suggest", { q: q }, function (items) {
                var $box = $("#searchSuggest");
                if (!items.length) { $box.addClass("d-none").empty(); return; }
                $box.html(items.map(function (p) {
                    return '<a class="suggest-item" href="/san-pham/' + encodeURIComponent(p.slug) + '"><img src="' + esc(p.imageUrl) + '" alt="Ảnh minh họa sản phẩm ' + esc(p.name) + '" width="52" height="39" loading="lazy" />' +
                        '<span class="flex-grow-1">' + esc(p.name) + '</span><strong>' + money(p.price) + "</strong></a>";
                }).join("")).removeClass("d-none");
            });
        }, 220);
    });
    $(document).on("click", function (e) {
        if (!$(e.target).closest(".search-box").length) $("#searchSuggest").addClass("d-none");
    });

    // Tải thêm sản phẩm bằng Ajax gọi RESTful API.
    $("#loadMoreBtn").on("click", function () {
        var $btn = $(this);
        var page = parseInt($btn.data("page"), 10) + 1;
        var params = {
            search: $btn.data("search") || "", categoryId: $btn.data("category") || "",
            brandId: $btn.data("brand") || "", minPrice: $btn.data("min") || "",
            maxPrice: $btn.data("max") || "", sort: $btn.data("sort") || "",
            page: page, pageSize: 8
        };
        $btn.prop("disabled", true).text("Đang tải...");
        $.getJSON("/api/products", params, function (res) {
            var html = res.items.map(function (p) {
                var discount = p.salePrice && p.salePrice < p.price
                    ? '<span class="discount-badge">-' + Math.round((1 - p.salePrice / p.price) * 100) + "%</span>" : "";
                var oldPrice = p.salePrice && p.salePrice < p.price ? "<del>" + money(p.price) + "</del>" : "";
                return '<div class="col-6 col-md-4 col-xl-3"><article class="product-card h-100">' +
                    '<a href="/san-pham/' + encodeURIComponent(p.slug) + '" class="product-thumb"><img src="' + esc(p.imageUrl) + '" alt="Ảnh minh họa sản phẩm ' + esc(p.name) + '" width="1000" height="750" loading="lazy" />' + discount + "</a>" +
                    '<div class="product-body"><div class="product-brand">' + esc(p.brand) + "</div>" +
                    '<h3><a href="/san-pham/' + encodeURIComponent(p.slug) + '">' + esc(p.name) + "</a></h3>" +
                    '<div class="price-row"><strong>' + money(p.effectivePrice) + "</strong>" + oldPrice + "</div>" +
                    '<div class="stock">' + (p.stock > 0 ? "Còn " + p.stock + " sản phẩm" : "Hết hàng") + "</div>" +
                    '<button class="btn btn-accent w-100 add-to-cart" data-id="' + p.id + '"' + (p.stock <= 0 ? " disabled" : "") + ">Thêm vào giỏ</button>" +
                    "</div></article></div>";
            }).join("");
            $("#productGrid").append(html);
            $btn.data("page", page);
            if (!res.hasMore) $btn.remove();
            else $btn.prop("disabled", false).text("Xem thêm sản phẩm");
        }).fail(function () {
            $btn.prop("disabled", false).text("Xem thêm sản phẩm");
            toast("Không tải thêm được sản phẩm, vui lòng thử lại.");
        });
    });

    // Cập nhật giỏ hàng bằng Ajax.
    $(document).on("change", ".cart-qty", function () {
        var $input = $(this), id = $input.data("id"), key = $input.data("key"),
            qty = parseInt($input.val(), 10) || 0, $row = $input.closest("tr");
        $.ajax({
            url: "/Cart/Update", method: "POST",
            data: { productId: id, lineKey: key, quantity: qty, __RequestVerificationToken: token },
            success: function (res) {
                $("#cartBadge").text(res.cartCount);
                $("#cartSubtotal").text(money(res.subtotal));
                if (res.message) toast(res.message);
                if (res.quantity <= 0) { location.reload(); return; }
                $input.val(res.quantity);
                if (key && key.charAt(0) === "c") location.reload();
                else $row.find(".line-total").text(money(res.lineTotal));
            },
            error: function () {
                toast("Không cập nhật được giỏ hàng, vui lòng thử lại.");
                location.reload();
            }
        });
    });
    $(document).on("click", ".cart-remove", function () {
        var id = $(this).data("id"), key = $(this).data("key"), $row = $(this).closest("tr");
        $.ajax({
            url: "/Cart/Remove", method: "POST",
            data: { productId: id, lineKey: key, __RequestVerificationToken: token },
            success: function (res) {
                $("#cartBadge").text(res.cartCount);
                $("#cartSubtotal").text(money(res.subtotal));
                toast("Đã xóa sản phẩm khỏi giỏ hàng.");
                $row.remove();
                if (res.cartCount === 0) location.reload();
            },
            error: function () { toast("Không xóa được sản phẩm, vui lòng thử lại."); }
        });
    });

    // Kiểm tra mã giảm giá bằng Ajax gọi RESTful API.
    $("#checkVoucherBtn").on("click", function () {
        var code = $("#voucherCode").val().trim();
        if (!code) { toast("Vui lòng nhập mã giảm giá."); return; }
        $.ajax({
            url: "/api/cart/voucher", method: "POST", contentType: "application/json",
            data: JSON.stringify({ code: code }),
            success: function (res) {
                $("#voucherMsg").text(res.message).toggleClass("text-success", res.valid).toggleClass("text-danger", !res.valid);
                if (res.valid) {
                    $("#discountRow").removeClass("d-none");
                    $("#discountValue").text("-" + money(res.discount));
                    $("#shippingValue").text(res.shippingFee === 0 ? "Miễn phí" : money(res.shippingFee));
                    $("#totalValue").text(money(res.total));
                } else {
                    // Mã không dùng được: bỏ dòng giảm giá và tính lại tổng,
                    // không giữ số tiền của mã hợp lệ trước đó.
                    $("#discountRow").addClass("d-none");
                    $("#discountValue").text("0đ");
                    $("#totalValue").text(money(res.total));
                }
            },
            error: function () { toast("Không kiểm tra được mã giảm giá."); }
        });
    });

    // Trang thanh toán tải lại sau lỗi biểu mẫu mà vẫn còn mã giảm giá:
    // kiểm tra lại ngay để tổng tiền hiển thị khớp mã đang nhập.
    if ($("#voucherCode").length && $("#voucherCode").val().trim()) {
        $("#checkVoucherBtn").trigger("click");
    }

    // Bộ lọc sản phẩm trên điện thoại: khối gập mở bằng nút.
    $("#filterToggle").on("click", function () {
        var open = $("#filterBody").toggleClass("open").hasClass("open");
        $(this).attr("aria-expanded", open ? "true" : "false");
    });
    // Nếu đang có bộ lọc áp dụng, mở sẵn khối lọc trên điện thoại.
    if (location.search && $("#filterBody").length) {
        $("#filterBody").addClass("open");
        $("#filterToggle").attr("aria-expanded", "true");
    }

    // Đăng ký nhận khuyến mãi bằng Ajax.
    $("#newsletterForm").on("submit", function (e) {
        e.preventDefault();
        var email = $(this).find('input[name="email"]').val();
        $.ajax({
            url: "/Contact/Subscribe", method: "POST",
            data: { email: email, __RequestVerificationToken: token },
            success: function (res) { $("#newsletterMsg").text(res.message); },
            error: function (xhr) { $("#newsletterMsg").text((xhr.responseJSON && xhr.responseJSON.message) || "Đăng ký chưa thành công."); }
        });
    });
})();
