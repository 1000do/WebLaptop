<!-- Project code file locations (maintain this list at the top of each file):
 - README.md -->

1. Clone project về máy và cấu hình file .env
git clone https://gitlab.com/Tunuyen0s/ltshop232.git
cd ltshop232

// Copy file cấu hình môi trường
cp .env.example .env 
vào cấu hình .env

2. Chạy lệnh sau trong thư mục gốc của project: ! chạy hệ thống, seed data, ...
docker compose up -d --build

http://localhost:8080/swagger
http://localhost:8081


================================================================================
❗ Common Errors & Fixes
❌ API trả 500 – Cloudinary environment variables are missing

Nguyên nhân

Chưa cấu hình Cloudinary

.env chưa có key

Cách fix

Không cần fix nếu không dùng upload

Hoặc bật Cloudinary:

CLOUDINARY_ENABLED=true

❌ SQL login failed / Cannot connect to SQL Server

Nguyên nhân

Chưa copy .env

SA_PASSWORD không đúng chuẩn

Cách fix

cp .env.example .env
docker compose up -d --build

❌ Razor không gọi được API

Nguyên nhân

Dùng localhost trong Docker

Cách fix

ApiSettings__BaseUrl=http://ltshop-api:8080

❌ Discount nhập 10.00 bị lỗi validation

Nguyên nhân

DTO cũ dùng int

Form gửi decimal

Cách fix

public decimal? Discount { get; set; }

❌ Docker build lỗi /app/publish not found

Nguyên nhân

COPY sai stage

Cách fix

COPY --from=publish /app/publish .



 ===============================================================================

 ❓ Các lệnh Docker thường dùng
Xem container đang chạy
docker ps

Xem log API
docker logs ltshop-api

Xem log Razor
docker logs ltshop-razor

Dừng hệ thống
docker compose down

Dừng + xoá dữ liệu DB
docker compose down -v

Trường hợp 1: sửa Razor / API
docker compose up -d --build

Trường hợp 2: chỉ restart container
docker compose restart razor
docker compose restart api


✨ Tác giả

Tu Nguyen
GitLab: https://gitlab.com/Tunuyen0s