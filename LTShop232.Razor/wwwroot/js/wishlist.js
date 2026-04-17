// ==========================================
// 1. TOGGLE WISHLIST
// ==========================================
async function toggleWishlist(e, productId) {
    e.preventDefault();
    e.stopPropagation();

    if (!window.isLoggedIn) {
        alert("Please login to use wishlist");
        window.location.href = "/User/Login";
        return;
    }

    const btn = e.currentTarget;
    const icon = btn.querySelector("i");

    try {
        if (btn.classList.contains("active")) {
            // REMOVE
            const res = await fetch(`${window.apiUrl}api/Wishlist/${productId}`, {
                method: "DELETE",
                headers: getAuthHeaders()
            });

            if (res.ok) {
                btn.classList.remove("active");
                icon.className = "bi bi-heart";
            }
        } else {
            // ADD
            const res = await fetch(`${window.apiUrl}api/Wishlist/${productId}`, {
                method: "POST",
                headers: getAuthHeaders()
            });

            if (res.ok) {
                btn.classList.add("active");
                icon.className = "bi bi-heart-fill";
            }
        }
    } catch (err) {
        console.error("Wishlist error:", err);
    }
}
// ==========================================
// 2. LOAD USER WISHLIST
// ==========================================
async function loadWishlistState() {
    if (!window.isLoggedIn) return;

    try {
        const res = await fetch(`${window.apiUrl}api/Wishlist`, {
            headers: getAuthHeaders()
        });

        if (!res.ok) return;

        const data = await res.json();
        const ids = data.map(x => x.productId);

        document.querySelectorAll(".wishlist-btn").forEach(btn => {
            const pid = parseInt(btn.dataset.productId);
            if (ids.includes(pid)) {
                btn.classList.add("active");
                btn.querySelector("i").className = "bi bi-heart-fill";
            }
        });

    } catch (err) {
        console.warn("Cannot load wishlist");
    }
}

document.addEventListener("DOMContentLoaded", loadWishlistState);
