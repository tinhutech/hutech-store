// NexTech Store - jQuery + Ajax theo chương trình môn học.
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
    window.NexTech = { money: money, toast: toast, token: token };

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
                    return '<a class="suggest-item" href="/san-pham/' + p.slug + '"><img src="' + p.imageUrl + '" alt="" />' +
                        '<span class="flex-grow-1">' + $("<div>").text(p.name).html() + '</span><strong>' + money(p.price) + "</strong></a>";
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
                    '<a href="/san-pham/' + p.slug + '" class="product-thumb"><img src="' + p.imageUrl + '" alt="" loading="lazy" />' + discount + "</a>" +
                    '<div class="product-body"><div class="product-brand">' + $("<div>").text(p.brand).html() + "</div>" +
                    '<h3><a href="/san-pham/' + p.slug + '">' + $("<div>").text(p.name).html() + "</a></h3>" +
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
        var id = $(this).data("id"), key = $(this).data("key"), qty = parseInt($(this).val(), 10) || 0, $row = $(this).closest("tr");
        $.ajax({
            url: "/Cart/Update", method: "POST",
            data: { productId: id, lineKey: key, quantity: qty, __RequestVerificationToken: token },
            success: function (res) {
                $("#cartBadge").text(res.cartCount);
                $("#cartSubtotal").text(money(res.subtotal));
                if (qty <= 0) $row.remove();
                else if (key && key.charAt(0) === "c") location.reload();
                else $row.find(".line-total").text(money(res.lineTotal));
                if (res.cartCount === 0) location.reload();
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
                $row.remove();
                if (res.cartCount === 0) location.reload();
            }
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
                }
            },
            error: function () { toast("Không kiểm tra được mã giảm giá."); }
        });
    });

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
