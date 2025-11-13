# 📊 PHÂN TÍCH HỆ THỐNG STAGEFLOW

## 🎯 TỔNG QUAN DỰ ÁN

**StageFlow** là một nền tảng trực tuyến kết nối khách hàng với các nghệ sĩ để đặt lịch biểu diễn cho các sự kiện. Hệ thống được thiết kế với 3 vai trò chính: Khách hàng (Customer), Nghệ sĩ (Artist), và Quản trị viên (Admin).

---

## 🏗️ KIẾN TRÚC HỆ THỐNG

### **Frontend Architecture:**

```
┌─────────────────────────────────────────────────────┐
│                    FRONTEND LAYER                    │
├─────────────────────────────────────────────────────┤
│  ASP.NET Core Razor Pages + TailwindCSS + Vanilla JS│
│                                                       │
│  ┌──────────────┐  ┌──────────────┐  ┌────────────┐│
│  │   Customer   │  │    Artist    │  │   Admin    ││
│  │    Pages     │  │    Pages     │  │   Pages    ││
│  └──────────────┘  └──────────────┘  └────────────┘│
│                                                       │
│  ┌─────────────────────────────────────────────────┐│
│  │         Mock Data Layer (localStorage)          ││
│  └─────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────┘
```

### **Tech Stack:**
- **Backend Framework**: ASP.NET Core 8.0
- **Frontend**: Razor Pages (Server-side rendering)
- **CSS**: TailwindCSS 3.x (via CDN)
- **JavaScript**: Vanilla JS (ES6+)
- **State Management**: localStorage (mock)
- **UI/UX**: Dark theme, Modern gradient design

---

## 👥 PHÂN TÍCH CÁC VAI TRÒ

### **1. KHÁCH HÀNG (Customer)**

**Mục tiêu:** Tìm kiếm và đặt lịch nghệ sĩ cho sự kiện

**Các tính năng:**
- ✅ Xem danh sách nghệ sĩ với bộ lọc
- ✅ Tìm kiếm theo tên, thể loại, giá
- ✅ Xem chi tiết nghệ sĩ (profile, đánh giá, lịch rảnh)
- ✅ Đặt lịch biểu diễn
- ✅ Quản lý booking của mình
- ✅ Hủy booking
- ✅ Viết đánh giá sau khi hoàn thành

**User Journey:**
```
Trang chủ → Đăng ký → Khám phá nghệ sĩ → Xem chi tiết → 
Chọn lịch → Đặt booking → Quản lý booking → Đánh giá
```

---

### **2. NGHỆ SĨ (Artist)**

**Mục tiêu:** Nhận booking và quản lý lịch biểu diễn

**Các tính năng:**
- ✅ Dashboard với thống kê (doanh thu, booking, rating)
- ✅ Quản lý lịch rảnh (thêm/xóa)
- ✅ Xem yêu cầu booking
- ✅ Chấp nhận/Từ chối booking
- ✅ Xem lịch diễn sắp tới
- ✅ Theo dõi đánh giá từ khách hàng

**User Journey:**
```
Đăng ký → Dashboard → Thêm lịch rảnh → Nhận yêu cầu → 
Chấp nhận booking → Biểu diễn → Nhận đánh giá
```

---

### **3. QUẢN TRỊ VIÊN (Admin)**

**Mục tiêu:** Quản lý toàn bộ hệ thống

**Các tính năng:**
- ✅ Dashboard với thống kê tổng quan
- ✅ Quản lý người dùng (xem, tìm kiếm, lọc)
- ✅ Quản lý tất cả booking
- ✅ Xem nhật ký hệ thống
- ✅ Thống kê doanh thu

**User Journey:**
```
Đăng nhập → Dashboard → Quản lý users/bookings → 
Xem logs → Thống kê
```

---

## 🔄 LUỒNG HOẠT ĐỘNG CHI TIẾT

### **A. LUỒNG ĐẶT LỊCH (BOOKING FLOW)**

```
┌─────────────┐
│  Customer   │
│  Discovery  │
└──────┬──────┘
       │
       ▼
┌─────────────────┐
│ Chọn Artist     │
│ Xem chi tiết    │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Xem lịch rảnh   │
│ Chọn time slot  │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Điền thông tin  │
│ - Tên sự kiện   │
│ - Địa điểm      │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Gửi yêu cầu     │
│ Status: PENDING │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Artist nhận     │
│ yêu cầu         │
└──────┬──────────┘
       │
    ┌──┴──┐
    │     │
    ▼     ▼
ACCEPT  REJECT
    │     │
    │     └──→ Status: CANCELLED
    │
    ▼
Status: CONFIRMED
    │
    ▼
Biểu diễn
    │
    ▼
Status: COMPLETED
    │
    ▼
Customer đánh giá
```

### **B. LUỒNG QUẢN LÝ LỊCH (AVAILABILITY FLOW)**

```
┌─────────────┐
│   Artist    │
│  Dashboard  │
└──────┬──────┘
       │
       ▼
┌─────────────────┐
│ Availability    │
│ Management      │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Thêm lịch rảnh  │
│ - Chọn ngày     │
│ - Giờ bắt đầu   │
│ - Giờ kết thúc  │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Lưu vào hệ thống│
│ Hiển thị cho    │
│ customers       │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Customer có thể │
│ đặt lịch này    │
└─────────────────┘
```

### **C. LUỒNG ĐÁNH GIÁ (REVIEW FLOW)**

```
┌─────────────────┐
│ Booking hoàn    │
│ thành           │
│ (COMPLETED)     │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Customer nhận   │
│ thông báo       │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Mở modal đánh   │
│ giá             │
│ - Chọn sao 1-5  │
│ - Viết comment  │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Gửi đánh giá    │
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Hiển thị trên   │
│ artist profile  │
│ Cập nhật rating │
└─────────────────┘
```

---

## 📱 CÁC TRANG VÀ CHỨC NĂNG

### **1. Trang chủ (Index.cshtml)**
**Route:** `/`

**Nội dung:**
- Hero section với slogan
- 2 CTA buttons (Khám phá / Đăng ký)
- Features section (3 cards)
- Footer

**Mục đích:** Landing page, giới thiệu dịch vụ

---

### **2. Đăng nhập (Login.cshtml)**
**Route:** `/Login`

**Chức năng:**
- Form email + password
- Remember me checkbox
- Quên mật khẩu link
- Redirect dựa trên role

**Mock logic:**
```javascript
// Customer → /Discovery
// Artist → /ArtistDashboard
// Admin → /AdminDashboard
```

---

### **3. Đăng ký (Register.cshtml)**
**Route:** `/Register`

**Chức năng:**
- Form đầy đủ (tên, email, phone, password)
- Chọn role (Customer/Artist)
- Auto-login sau đăng ký
- Redirect theo role

---

### **4. Khám phá nghệ sĩ (Discovery.cshtml)**
**Route:** `/Discovery`

**Chức năng:**
- Grid 3 cột responsive
- Search bar
- Filter theo genre
- Filter theo giá
- Artist cards với hover effect
- Click → Artist Detail

**Mock data:** 6 nghệ sĩ

---

### **5. Chi tiết nghệ sĩ (ArtistDetail.cshtml)**
**Route:** `/ArtistDetail?id={id}`

**Sections:**
1. **Profile Header**
   - Avatar
   - Tên nghệ sĩ
   - Genres
   - Rating
   - Bio

2. **Stats Cards (4 cards)**
   - Giá/giờ
   - Số năm kinh nghiệm
   - Số show đã diễn
   - Địa điểm

3. **Availability Section**
   - Danh sách time slots
   - Chọn slot → Enable button đặt lịch

4. **Booking Modal**
   - Hiển thị thông tin đã chọn
   - Form: Tên sự kiện, Địa điểm
   - Button Gửi yêu cầu

5. **Reviews Section**
   - Danh sách đánh giá
   - Star rating
   - Comment
   - Tên khách hàng

---

### **6. Booking của tôi (MyBookings.cshtml)**
**Route:** `/MyBookings`

**Chức năng:**
- Tabs theo status:
  - Chờ xác nhận (Pending)
  - Đã xác nhận (Confirmed)
  - Đã hoàn thành (Completed)
  - Đã hủy (Cancelled)

- Action buttons:
  - Pending/Confirmed → Hủy booking
  - Completed → Viết đánh giá

- Review Modal:
  - 5 star rating
  - Textarea comment
  - Submit button

---

### **7. Dashboard nghệ sĩ (ArtistDashboard.cshtml)**
**Route:** `/ArtistDashboard`

**Stats Cards (3):**
1. Doanh thu tháng này (VNĐ)
2. Booking chờ duyệt (số lượng)
3. Đánh giá trung bình (rating)

**Sections:**
1. **Yêu cầu chờ duyệt**
   - Danh sách pending bookings
   - Buttons: Chấp nhận / Từ chối

2. **Lịch diễn sắp tới**
   - Danh sách confirmed bookings
   - Hiển thị thông tin

---

### **8. Quản lý booking nghệ sĩ (ArtistBookings.cshtml)**
**Route:** `/ArtistBookings`

**Chức năng:**
- Tabs theo status (4 tabs)
- Hiển thị full info booking
- Actions theo status:
  - Pending → Accept/Reject
  - Confirmed → Cancel
  - Completed/Cancelled → Chỉ xem

---

### **9. Quản lý lịch rảnh (Availability.cshtml)**
**Route:** `/Availability`

**Sections:**
1. **Form thêm lịch**
   - Date picker
   - Start time
   - End time
   - Button Submit

2. **Danh sách lịch rảnh**
   - List view
   - Format: "Thứ X, ngày X tháng X - HH:MM - HH:MM"
   - Button Xóa

---

### **10. Admin Dashboard (AdminDashboard.cshtml)**
**Route:** `/AdminDashboard`

**Stats Overview (4 cards):**
1. Tổng người dùng
2. Số nghệ sĩ
3. Booking tháng này
4. Tổng doanh thu

**3 Tabs:**

1. **Quản lý người dùng**
   - Table với columns: ID, Tên, Email, Role, Status, Ngày tạo
   - Search bar
   - Filter theo role

2. **Quản lý Booking**
   - Table với booking info
   - Filter theo status

3. **Nhật ký hệ thống**
   - List view logs
   - Info: Action, User, Timestamp, Status

---

## 🎨 UI/UX DESIGN

### **Color Palette:**

```
Primary (Amber):   #fbbf24  rgb(251, 191, 36)
Secondary (Orange): #f97316  rgb(249, 115, 22)
Background:        #020617  rgb(2, 6, 23)    [slate-950]
Surface:           #1e293b  rgb(30, 41, 59)  [slate-800]
Border:            #334155  rgb(51, 65, 85)  [slate-700]
Text Primary:      #f8fafc  rgb(248, 250, 252) [slate-50]
Text Secondary:    #94a3b8  rgb(148, 163, 184) [slate-400]
```

### **Typography:**

```
Headings:
- h1: text-5xl md:text-7xl (48px/72px)
- h2: text-4xl (36px)
- h3: text-2xl (24px)

Body: text-base (16px)
Small: text-sm (14px)
```

### **Spacing:**

```
Sections: py-20 (5rem vertical padding)
Cards: p-8 (2rem padding)
Gaps: gap-4, gap-6, gap-8
```

### **Border Radius:**

```
Buttons: rounded-lg (0.5rem)
Cards: rounded-xl, rounded-2xl (0.75rem, 1rem)
```

### **Shadows:**

```
Cards hover: shadow-lg shadow-amber-400/10
```

---

## 📦 MOCK DATA STRUCTURE

### **User Object:**
```javascript
{
  id: number,
  email: string,
  name: string,
  phone: string,
  role: "customer" | "artist" | "admin",
  created_at: string
}
```

### **Artist Object:**
```javascript
{
  id: number,
  stage_name: string,
  genres: string,           // "Pop, Ballad"
  price_per_hour: number,   // 500000
  rating_avg: number,       // 4.9
  avatar_url: string,
  bio: string,
  experience_years: number,
  location: string,
  total_shows: number
}
```

### **Booking Object:**
```javascript
{
  id: number,
  customer_id: number,
  customer_name: string,
  artist_id: number,
  artist_name: string,
  event_title: string,
  event_date: string,       // "2025-01-15"
  start_time: string,       // "19:00"
  end_time: string,         // "22:00"
  status: "pending" | "confirmed" | "completed" | "cancelled",
  price: number,
  location: string,
  created_at: string
}
```

### **Availability Slot:**
```javascript
{
  id: number,
  artist_id: number,
  date: string,             // "2025-01-15"
  start_time: string,       // "19:00"
  end_time: string,         // "22:00"
  is_booked: boolean
}
```

### **Review Object:**
```javascript
{
  id: number,
  booking_id: number,
  artist_id: number,
  customer_id: number,
  customer_name: string,
  rating: number,           // 1-5
  comment: string,
  created_at: string
}
```

---

## 🔐 AUTHENTICATION (Mock)

### **Cơ chế hiện tại:**

```javascript
// Lưu user vào localStorage
localStorage.setItem('stageflow_user', JSON.stringify({
  id: 1,
  email: "user@example.com",
  name: "User Name",
  role: "customer"
}));

// Check authentication
function checkAuth() {
  const user = localStorage.getItem('stageflow_user');
  return user ? JSON.parse(user) : null;
}

// Logout
function logout() {
  localStorage.removeItem('stageflow_user');
  window.location.href = '/';
}
```

### **Redirect Logic:**

```javascript
// After login/register:
if (user.role === "customer") {
  redirect("/Discovery");
} else if (user.role === "artist") {
  redirect("/ArtistDashboard");
} else if (user.role === "admin") {
  redirect("/AdminDashboard");
}
```

---

## 🚀 CÁC TÍNH NĂNG NÂNG CAO (Future)

### **1. Real-time Notifications**
- WebSocket hoặc SignalR
- Thông báo khi có booking mới
- Thông báo khi booking được chấp nhận/từ chối

### **2. Payment Integration**
- VNPay, MoMo, ZaloPay
- Thanh toán online
- Lưu lịch sử thanh toán

### **3. Chat System**
- Chat giữa customer và artist
- Hỏi đáp trước khi book
- Share media (images, videos)

### **4. Advanced Search**
- Filter theo location
- Filter theo availability
- Sort theo rating, giá, kinh nghiệm

### **5. Calendar View**
- Hiển thị lịch dạng calendar
- Drag & drop để chọn ngày
- Xem conflicts

### **6. Artist Portfolio**
- Upload videos biểu diễn
- Photo gallery
- Certificates

### **7. Analytics Dashboard**
- Biểu đồ doanh thu
- Xu hướng booking
- Popular genres
- Peak times

---

## 📊 DATABASE SCHEMA (Recommendation)

### **Tables:**

```sql
-- Users
CREATE TABLE Users (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  Email VARCHAR(255) UNIQUE NOT NULL,
  Password VARCHAR(255) NOT NULL,
  FullName VARCHAR(255) NOT NULL,
  Phone VARCHAR(20),
  Role ENUM('customer', 'artist', 'admin') NOT NULL,
  Status ENUM('active', 'inactive') DEFAULT 'active',
  CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
  UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Artists (Extended profile)
CREATE TABLE Artists (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  UserId INT UNIQUE NOT NULL,
  StageName VARCHAR(255) NOT NULL,
  Bio TEXT,
  Genres VARCHAR(255),
  PricePerHour DECIMAL(10,2) NOT NULL,
  ExperienceYears INT DEFAULT 0,
  Location VARCHAR(255),
  AvatarUrl VARCHAR(500),
  FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Availability
CREATE TABLE Availability (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  ArtistId INT NOT NULL,
  Date DATE NOT NULL,
  StartTime TIME NOT NULL,
  EndTime TIME NOT NULL,
  IsBooked BOOLEAN DEFAULT FALSE,
  FOREIGN KEY (ArtistId) REFERENCES Artists(Id),
  INDEX idx_artist_date (ArtistId, Date)
);

-- Bookings
CREATE TABLE Bookings (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  CustomerId INT NOT NULL,
  ArtistId INT NOT NULL,
  AvailabilityId INT,
  EventTitle VARCHAR(255) NOT NULL,
  EventDate DATE NOT NULL,
  StartTime TIME NOT NULL,
  EndTime TIME NOT NULL,
  Location VARCHAR(500),
  Price DECIMAL(10,2) NOT NULL,
  Status ENUM('pending', 'confirmed', 'completed', 'cancelled') DEFAULT 'pending',
  CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
  UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  FOREIGN KEY (CustomerId) REFERENCES Users(Id),
  FOREIGN KEY (ArtistId) REFERENCES Artists(Id),
  FOREIGN KEY (AvailabilityId) REFERENCES Availability(Id),
  INDEX idx_customer (CustomerId),
  INDEX idx_artist (ArtistId),
  INDEX idx_status (Status)
);

-- Reviews
CREATE TABLE Reviews (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  BookingId INT UNIQUE NOT NULL,
  ArtistId INT NOT NULL,
  CustomerId INT NOT NULL,
  Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
  Comment TEXT,
  CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (BookingId) REFERENCES Bookings(Id),
  FOREIGN KEY (ArtistId) REFERENCES Artists(Id),
  FOREIGN KEY (CustomerId) REFERENCES Users(Id),
  INDEX idx_artist (ArtistId)
);

-- System Logs
CREATE TABLE SystemLogs (
  Id INT PRIMARY KEY AUTO_INCREMENT,
  UserId INT,
  Action VARCHAR(255) NOT NULL,
  Details TEXT,
  Status ENUM('success', 'failed') DEFAULT 'success',
  CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (UserId) REFERENCES Users(Id),
  INDEX idx_created_at (CreatedAt)
);
```

---

## 🔄 API INTEGRATION GUIDE

### **Các bước tích hợp Backend:**

1. **Tạo API Controllers:**
   - AuthController
   - ArtistsController
   - BookingsController
   - AvailabilityController
   - ReviewsController
   - AdminController

2. **Update JavaScript files:**
   - Thay localStorage bằng fetch/axios calls
   - Add error handling
   - Add loading states
   - Add success/error notifications

3. **Implement Authentication:**
   - JWT tokens
   - Middleware protection
   - Role-based authorization

4. **Add Validation:**
   - Server-side validation
   - Client-side validation enhancement
   - Custom error messages

---

## 🎯 KẾT LUẬN

### **Điểm mạnh:**
✅ UI/UX đẹp, hiện đại, responsive
✅ Cấu trúc code rõ ràng, dễ maintain
✅ Separation of concerns tốt
✅ Mock data đầy đủ để demo
✅ Luồng hoạt động logic, dễ hiểu

### **Điểm cần cải thiện:**
⚠️ Chưa có backend integration
⚠️ Authentication đơn giản (localStorage)
⚠️ Chưa có validation phức tạp
⚠️ Chưa có error handling toàn diện
⚠️ Chưa có loading states
⚠️ Chưa có real-time features

### **Roadmap tiếp theo:**
1. Xây dựng Backend API (ASP.NET Core Web API)
2. Tích hợp Database (SQL Server/PostgreSQL)
3. Implement JWT Authentication
4. Add Payment Gateway
5. Real-time notifications với SignalR
6. Deploy production

---

**Tài liệu này được tạo bởi:** StageFlow Development Team
**Ngày:** January 2025
**Version:** 1.0.0

