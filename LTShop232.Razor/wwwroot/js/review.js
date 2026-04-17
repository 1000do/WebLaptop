
// 1. AJAX: THÊM MỚI REVIEW
async function submitReview(e, productId) {
    e.preventDefault(); // Chặn hành vi load lại trang của HTML Form

    const form = e.target;
    const formData = new FormData(form);
    const star = formData.get('Star');
    const comment = formData.get('Comment');

    const btn = document.getElementById('btnSubmitReview');
    const oldText = btn.innerHTML;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm"></span> Đang gửi...';
    btn.disabled = true;

    try {
        const res = await fetch(`${window.apiUrl}api/review`, {
            method: 'POST',
            headers: getAuthHeaders(), // Gọi hàm từ cart.js
            body: JSON.stringify({
                productId: productId,
                star: parseInt(star),
                comment: comment
            })
        });

        if (res.ok) {
            // Thành công, reload lại để hiển thị comment mới và cập nhật số sao
            window.location.reload();
        } else {
            const err = await res.json();
            alert(err.message || "Đã có lỗi xảy ra.");
            btn.innerHTML = oldText;
            btn.disabled = false;
        }
    } catch (error) {
        console.error(error);
        alert("Lỗi kết nối đến máy chủ.");
        btn.innerHTML = oldText;
        btn.disabled = false;
    }
}

// 2. AJAX: XÓA REVIEW
async function deleteReview(reviewId) {
    if (!confirm('Bạn có chắc chắn muốn xóa đánh giá này?')) return;

    try {
        const res = await fetch(`${window.apiUrl}api/review/${reviewId}`, {
            method: 'DELETE',
            headers: getAuthHeaders() // Phải có Token mới xóa được
        });

        if (res.ok) {
            window.location.reload();
        } else {
            const err = await res.json();
            alert(err.message || "Không thể xóa đánh giá này.");
        }
    } catch (error) {
        console.error(error);
        alert("Lỗi kết nối đến máy chủ.");
    }
}

// 3. HIỂN THỊ MODAL SỬA REVIEW
function openEditModal(reviewId, star, comment) {
    // Đổ dữ liệu cũ vào Form Sửa
    document.getElementById('editReviewId').value = reviewId;
    document.getElementById('editComment').value = comment;
    document.getElementById(`edit-rating-${star}`).checked = true;

    var editModal = new bootstrap.Modal(document.getElementById('editReviewModal'));
    editModal.show();
}

// 4. AJAX: LƯU SỬA ĐÁNH GIÁ
async function submitEditReview(e) {
    e.preventDefault();

    const form = e.target;
    const formData = new FormData(form);
    const reviewId = document.getElementById('editReviewId').value;
    const star = formData.get('EditStar');
    const comment = document.getElementById('editComment').value;

    const btn = document.getElementById('btnSubmitEdit');
    const oldText = btn.innerHTML;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm"></span> Đang lưu...';
    btn.disabled = true;

    try {
        const res = await fetch(`${window.apiUrl}api/review/${reviewId}`, {
            method: 'PUT',
            headers: getAuthHeaders(),
            body: JSON.stringify({
                reviewId: parseInt(reviewId),
                star: parseInt(star),
                comment: comment
            })
        });

        if (res.ok) {
            window.location.reload();
        } else {
            const err = await res.json();
            alert(err.message || "Lỗi khi cập nhật.");
            btn.innerHTML = oldText;
            btn.disabled = false;
        }
    } catch (error) {
        console.error(error);
        alert("Lỗi kết nối.");
        btn.innerHTML = oldText;
        btn.disabled = false;
    }
}

// 5. AJAX: XEM TẤT CẢ (Đã tối ưu lại)
async function loadAllReviews(productId) {
    var modal = new bootstrap.Modal(document.getElementById('reviewModal'));
    modal.show();

    const content = document.getElementById('reviewModalContent');

    try {
        // Xem tất cả không bắt buộc token, nhưng truyền vào cũng không sao
        const res = await fetch(`${window.apiUrl}api/review/product/${productId}`);
        if (res.ok) {
            const reviews = await res.json();
            let html = '';
            if (reviews.length === 0) html = '<p class="text-muted">Chưa có đánh giá nào.</p>';
            else {
                reviews.forEach(r => {
                    let stars = '';
                    for (let i = 1; i <= 5; i++) stars += `<i class="bi ${i <= r.star ? 'bi-star-fill text-warning' : 'bi-star text-secondary'}"></i> `;

                    html += `
                            <div class="d-flex mb-3 border-bottom pb-3 text-start">
                                <img src="${r.userAvatar || '/images/no-avt.png'}" class="rounded-circle me-3" width="50" height="50" style="object-fit:cover">
                                <div>
                                    <div class="d-flex justify-content-between align-items-center mb-1">
                                        <h6 class="fw-bold mb-0 me-3">${r.userName}</h6>
                                        <small class="text-muted">${r.timeAgo}</small>
                                    </div>
                                    <div class="mb-1 small">${stars}</div>
                                    <p class="mb-0 text-dark">${r.comment}</p>
                                </div>
                            </div>`;
                });
            }
            content.innerHTML = html;
        } else {
            content.innerHTML = '<p class="text-danger">Không thể tải dữ liệu.</p>';
        }
    } catch (e) {
        content.innerHTML = '<p class="text-danger">Lỗi kết nối server.</p>';
    }
}