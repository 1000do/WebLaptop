// --- HẰNG SỐ & CẤU HÌNH ---
const GUEST_CART_KEY = "guestCart";

// Hàm hỗ trợ lấy Header có kèm Token
function getAuthHeaders(explicitToken = null) {
    const headers = { 'Content-Type': 'application/json' };
    const tokenToUse = explicitToken || window.jwtToken;

    if (tokenToUse) {
        headers['Authorization'] = `Bearer ${tokenToUse}`;
    }
    return headers;
}

// ==========================================
// 1. THÊM VÀO GIỎ HÀNG
// ==========================================
async function addToCart(e, productId, quantity = 1) {
    if (e) {
        e.preventDefault();
        e.stopPropagation();
    }

    const btn = e ? e.currentTarget : null;
    let icon, originalClass;
    if (btn) {
        icon = btn.querySelector("i");
        originalClass = icon.className;
        icon.className = "bi bi-arrow-clockwise animate-spin";
    }

    if (window.isLoggedIn) {
        try {
            const res = await fetch(`${window.apiUrl}api/cart/add`, {
                method: 'POST',
                headers: getAuthHeaders(),
                body: JSON.stringify({ productId, quantity })
            });

            if (res.ok) {
                showSuccess(btn, icon, originalClass);
                window.dispatchEvent(new Event('cartUpdated'));
            } else {
                alert("Lỗi khi thêm vào giỏ!");
                if (icon) icon.className = originalClass;
            }
        } catch (err) {
            console.error(err);
            if (icon) icon.className = originalClass;
        }
    } else {
        let cart = JSON.parse(localStorage.getItem(GUEST_CART_KEY)) || [];
        let item = cart.find(x => x.productId === productId);

        if (item) item.quantity += quantity;
        else cart.push({ productId, quantity });

        localStorage.setItem(GUEST_CART_KEY, JSON.stringify(cart));

        showSuccess(btn, icon, originalClass);
        window.dispatchEvent(new Event('cartUpdated'));
    }
}

function showSuccess(btn, icon, originalClass) {
    if (!btn || !icon) return;
    btn.classList.remove("btn-primary");
    btn.classList.add("btn-success");
    icon.className = "bi bi-check-lg";
    setTimeout(() => {
        btn.classList.remove("btn-success");
        btn.classList.add("btn-primary");
        icon.className = originalClass;
    }, 1500);
}

// ==========================================
// 2. CẬP NHẬT SỐ LƯỢNG TRÊN HEADER
// ==========================================
async function updateCartBadge() {
    const badge = document.getElementById("cart-badge") || document.getElementById("cartCountBadge");
    if (!badge) return;

    if (window.isLoggedIn) {
        try {
            const res = await fetch(`${window.apiUrl}api/cart/count`, { headers: getAuthHeaders() });
            if (res.ok) {
                const data = await res.json();
                const count = data?.count ?? data?.itemCount ?? 0;
                toggleBadge(badge, count);
            }
        } catch (e) { console.warn("Lỗi API giỏ hàng", e); }
    } else {
        let cart = JSON.parse(localStorage.getItem(GUEST_CART_KEY)) || [];
        let count = cart.reduce((sum, item) => sum + item.quantity, 0);
        toggleBadge(badge, count);
    }
}

function toggleBadge(badge, count) {
    if (count > 0) {
        badge.innerText = count;
        badge.style.display = 'inline-block';
    } else {
        badge.style.display = 'none';
    }
}

// ==========================================
// 3. ĐỒNG BỘ GIỎ TẠM LÊN DB (SAU KHI LOGIN)
// ==========================================
async function syncGuestCartToApi(explicitToken = null) {
    let cart = JSON.parse(localStorage.getItem(GUEST_CART_KEY)) || [];
    if (cart.length === 0) {
        console.log("Giỏ hàng tạm trống, bỏ qua đồng bộ.");
        return;
    }

    try {
        console.log("Đang gọi API đồng bộ giỏ hàng...", cart);
        const res = await fetch(`${window.apiUrl}api/cart/sync`, {
            method: 'POST',
            headers: getAuthHeaders(explicitToken),
            body: JSON.stringify(cart)
        });

        if (res.ok) {
            localStorage.removeItem(GUEST_CART_KEY);
            console.log("Đồng bộ giỏ hàng thành công!");
        } else {
            const errorText = await res.text();
            console.error(`Lỗi đồng bộ từ API (Status: ${res.status}):`, errorText);
        }
    } catch (e) {
        console.error("Lỗi Request đồng bộ (Mất mạng hoặc sai URL):", e);
    }
}

// ==========================================
// 4. RENDER TRANG GIỎ HÀNG (Cart.cshtml)
// ==========================================
async function renderCartPage() {
    const tbody = document.getElementById("cartTableBody");
    const totalEl = document.getElementById("cartTotalPrice");
    const totalItemsEl = document.getElementById("cartTotalItems");
    if (!tbody || !totalEl) return;

    let html = '';
    let totalPrice = 0;
    let totalItems = 0;

    if (window.isLoggedIn) {
        try {
            const res = await fetch(`${window.apiUrl}api/cart/my-cart`, { headers: getAuthHeaders() });
            if (res.ok) {
                const data = await res.json();
                if (!data.items || data.items.length === 0) return renderEmptyCart(tbody, totalEl, totalItemsEl);

                data.items.forEach(item => {
                    totalPrice += item.price * item.quantity;
                    totalItems += item.quantity;
                    html += generateRowHtml(item.productId, item.productImage, item.productName, item.price, item.quantity);
                });
            }
        } catch (e) { }
    } else {
        let cart = JSON.parse(localStorage.getItem(GUEST_CART_KEY)) || [];
        if (cart.length === 0) return renderEmptyCart(tbody, totalEl, totalItemsEl);

        for (let item of cart) {
            try {
                const res = await fetch(`${window.apiUrl}api/products/${item.productId}`);
                if (res.ok) {
                    const p = await res.json();
                    let price = p.salePrice || p.price;
                    totalPrice += price * item.quantity;
                    totalItems += item.quantity;
                    html += generateRowHtml(item.productId, p.mainImage, p.name, price, item.quantity);
                }
            } catch (e) { }
        }
    }

    tbody.innerHTML = html;
    totalEl.innerText = totalPrice.toLocaleString('vi-VN') + ' ₫';
    if (totalItemsEl) totalItemsEl.innerText = totalItems;
}

function renderEmptyCart(tbody, totalEl, totalItemsEl) {
    tbody.innerHTML = `<tr><td colspan="5" class="text-center py-5 text-muted">
        <img src="https://cdn-icons-png.flaticon.com/512/11329/11329060.png" width="100" class="mb-3 opacity-50"><br>
        Giỏ hàng của bạn đang trống
    </td></tr>`;
    totalEl.innerText = "0 ₫";
    if (totalItemsEl) totalItemsEl.innerText = "0";
}

function generateRowHtml(id, image, name, price, qty) {
    let imgUrl = image || "/images/no-image.png";
    return `
    <tr>
        <td class="ps-4 py-3">
            <div class="d-flex align-items-center">
                <a href="/CustomersArea/ProductDetail/${id}"><img src="${imgUrl}" class="rounded border me-3" style="width: 70px; height: 70px; object-fit: cover;"></a>
                <div>
                    <a href="/CustomersArea/ProductDetail/${id}" class="text-decoration-none text-dark fw-semibold d-block text-truncate" style="max-width: 200px;">${name}</a>
                    <small class="text-muted">Mã SP: #${id}</small>
                </div>
            </div>
        </td>
        <td class="fw-bold text-muted">${price.toLocaleString('vi-VN')} ₫</td>
        <td>
            <div class="d-flex align-items-center">
                <!-- ✅ Đã truyền thêm tham số qty vào hàm changeItemQty -->
                <button class="btn btn-sm btn-outline-secondary rounded-circle px-2 py-1" onclick="changeItemQty(${id}, -1, ${qty})" ${qty <= 1 ? 'disabled' : ''}><i class="bi bi-dash"></i></button>
                <span class="mx-2 fw-bold" style="width: 20px; text-align: center;">${qty}</span>
                <button class="btn btn-sm btn-outline-secondary rounded-circle px-2 py-1" onclick="changeItemQty(${id}, 1, ${qty})" ${qty >= 5 ? 'disabled' : ''}><i class="bi bi-plus"></i></button>
            </div>
        </td>
        <td class="fw-bold text-danger">${(price * qty).toLocaleString('vi-VN')} ₫</td>
        <td class="pe-4 text-end">
            <button class="btn btn-link text-danger p-0 border-0" onclick="removeItem(${id})"><i class="bi bi-trash fs-5"></i></button>
        </td>
    </tr>`;
}

// ✅ SỬA ĐỔI: Sử dụng API PUT /api/cart/update để set chính xác số lượng mới
async function changeItemQty(productId, change, currentQty) {
    // Tính toán số lượng mới
    let newQty = currentQty + change;
    if (newQty < 1) return; // Không cho phép nhỏ hơn 1

    if (window.isLoggedIn) {
        try {
            // Gọi thẳng API update số lượng thay vì gọi addToCart
            const res = await fetch(`${window.apiUrl}api/cart/update?productId=${productId}&quantity=${newQty}`, {
                method: 'PUT',
                headers: getAuthHeaders()
            });

            if (res.ok) {
                // Tải lại bảng giỏ hàng sau khi Server xác nhận update thành công
                renderCartPage();
                window.dispatchEvent(new Event('cartUpdated'));
            } else {
                alert("Lỗi khi cập nhật số lượng!");
            }
        } catch (e) {
            console.error("Lỗi update giỏ hàng:", e);
        }
    } else {
        // Xử lý giỏ hàng tạm (Chưa đăng nhập)
        let cart = JSON.parse(localStorage.getItem(GUEST_CART_KEY)) || [];
        let item = cart.find(x => x.productId === productId);
        if (item) {
            item.quantity = newQty; // Gán thẳng số lượng mới
            localStorage.setItem(GUEST_CART_KEY, JSON.stringify(cart));
        }
        renderCartPage();
        window.dispatchEvent(new Event('cartUpdated'));
    }
}

async function removeItem(productId) {
    if (!confirm("Xóa sản phẩm này?")) return;

    if (window.isLoggedIn) {
        await fetch(`${window.apiUrl}api/cart/remove/${productId}`, { method: 'DELETE', headers: getAuthHeaders() });
    } else {
        let cart = JSON.parse(localStorage.getItem(GUEST_CART_KEY)) || [];
        cart = cart.filter(x => x.productId !== productId);
        localStorage.setItem(GUEST_CART_KEY, JSON.stringify(cart));
    }
    renderCartPage();
    window.dispatchEvent(new Event('cartUpdated'));
}

async function clearCart() {
    if (!confirm("Xóa sạch giỏ hàng?")) return;

    if (window.isLoggedIn) {
        await fetch(`${window.apiUrl}api/cart/clear`, { method: 'DELETE', headers: getAuthHeaders() });
    } else {
        localStorage.removeItem(GUEST_CART_KEY);
    }
    renderCartPage();
    window.dispatchEvent(new Event('cartUpdated'));
}

function checkout() {
    if (!window.isLoggedIn) {
        alert("Vui lòng đăng nhập để thanh toán!");
        window.location.href = "/User/Login";
    } else {
        window.location.href = "/CustomersArea/Checkout";
    }
}

document.addEventListener("DOMContentLoaded", () => {
    updateCartBadge();
    renderCartPage();
});
window.addEventListener('cartUpdated', updateCartBadge);