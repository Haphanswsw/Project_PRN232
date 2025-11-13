# StageFlow - Frontend Documentation

## 📋 Tổng quan

StageFlow là một nền tảng booking nghệ sĩ với giao diện hiện đại, được xây dựng bằng ASP.NET Core Razor Pages, TailwindCSS và Vanilla JavaScript.

## 🎨 Kiến trúc Frontend

### **Tech Stack:**
- **Framework**: ASP.NET Core Razor Pages (.NET 8.0)
- **CSS Framework**: TailwindCSS (via CDN)
- **JavaScript**: Vanilla JS (không dùng framework)
- **Design**: Dark theme với accent color amber/orange

### **Cấu trúc thư mục:**

```
StageFlow/
├── Pages/
│   ├── Index.cshtml              # Trang chủ
│   ├── Login.cshtml              # Đăng nhập
│   ├── Register.cshtml           # Đăng ký
│   ├── Discovery.cshtml          # Khám phá nghệ sĩ
│   ├── ArtistDetail.cshtml       # Chi tiết nghệ sĩ & đặt lịch
│   ├── MyBookings.cshtml         # Quản lý booking (khách hàng)
│   ├── ArtistDashboard.cshtml    # Dashboard nghệ sĩ
│   ├── ArtistBookings.cshtml     # Quản lý booking (nghệ sĩ)
│   ├── Availability.cshtml       # Quản lý lịch rảnh
│   └── AdminDashboard.cshtml     # Admin panel
│
└── wwwroot/
    ├── css/
    │   └── main.css              # Custom CSS & animations
    └── js/
        ├── main.js               # Utilities chung
        ├── auth.js               # Xác thực
        ├── discovery.js          # Khám phá nghệ sĩ
        ├── artist-detail.js      # Chi tiết & đặt lịch
        ├── artist-dashboard.js   # Dashboard nghệ sĩ
        ├── artist-bookings.js    # Booking nghệ sĩ
        ├── availability.js       # Quản lý lịch
        ├── my-bookings.js        # Booking khách hàng
        └── admin-dashboard.js    # Admin dashboard
```

## 🔄 Luồng hoạt động

### **1. KHÁCH HÀNG (Customer Flow):**

```
Trang chủ (/) 
  → Đăng ký/Đăng nhập (/Register hoặc /Login)
  → Khám phá nghệ sĩ (/Discovery)
  → Xem chi tiết nghệ sĩ (/ArtistDetail?id=X)
  → Chọn lịch & Đặt booking
  → Quản lý booking (/MyBookings)
  → Viết đánh giá (sau khi hoàn thành)
```

### **2. NGHỆ SĨ (Artist Flow):**

```
Đăng ký với role=artist (/Register)
  → Dashboard nghệ sĩ (/ArtistDashboard)
  → Quản lý lịch rảnh (/Availability)
  → Xem yêu cầu booking (/ArtistBookings)
  → Chấp nhận/Từ chối booking
  → Theo dõi doanh thu & đánh giá
```

### **3. ADMIN (Admin Flow):**

```
Đăng nhập admin (/Login)
  → Admin Dashboard (/AdminDashboard)
  → Tab 1: Quản lý người dùng
  → Tab 2: Quản lý booking
  → Tab 3: Nhật ký hệ thống
```

## 🎯 Các tính năng chính

### **Trang chủ (Index)**
- Hero section với CTA buttons
- Features showcase (3 cards)
- Responsive design
- Gradient background animations

### **Authentication**
- Form đăng nhập/đăng ký
- Role selection (Customer/Artist)
- Mock authentication với localStorage
- Auto-redirect dựa trên role

### **Discovery (Khám phá nghệ sĩ)**
- Grid layout responsive (3 cột)
- Filter theo genre và giá
- Search functionality
- Artist cards với hover effects
- Mock data: 6 nghệ sĩ mẫu

### **Artist Detail**
- Profile section với avatar
- Stats cards (giá/giờ, kinh nghiệm, số show, địa điểm)
- Chọn lịch rảnh (availability slots)
- Booking modal với form
- Reviews section
- Rating display

### **Artist Dashboard**
- Stats overview (3 cards):
  - Doanh thu tháng này
  - Booking chờ duyệt
  - Đánh giá trung bình
- Pending bookings list (Accept/Reject)
- Upcoming bookings list

### **Artist Bookings**
- Tabs: Pending, Confirmed, Completed, Cancelled
- Action buttons theo status
- Detailed booking info

### **Availability Management**
- Form thêm lịch rảnh
- List hiển thị lịch rảnh
- Delete functionality

### **My Bookings (Customer)**
- Tabs: Pending, Confirmed, Completed, Cancelled
- Cancel booking option
- Review modal (cho completed bookings)
- Star rating system

### **Admin Dashboard**
- 3 tabs:
  - Users management (table view)
  - Bookings management
  - System logs
- Stats overview (4 cards)
- Filter và search functionality

## 🎨 Design System

### **Colors:**
```css
Primary: amber-400 (#fbbf24)
Secondary: orange-500 (#f97316)
Background: slate-950 (#020617)
Surface: slate-800 (#1e293b)
Border: slate-700 (#334155)
Text: slate-50 (#f8fafc)
Muted: slate-400 (#94a3b8)
```

### **Typography:**
- Font: System font stack (native)
- Headings: Bold, large sizes (text-4xl, text-3xl)
- Body: text-base, text-slate-400

### **Animations:**
```css
- pulse-slow: 3s infinite (cho logo)
- scale-in: 0.3s (cho modals)
- slide-up: 0.5s (cho toast notifications)
- hover: transform scale(1.05) (cho buttons)
```

### **Components:**

**Badges (Status):**
```css
.badge-pending    # Yellow
.badge-confirmed  # Green
.badge-completed  # Gray
.badge-cancelled  # Red
```

**Cards:**
```css
.card-hover      # Border + shadow effect
```

**Buttons:**
- Primary: bg-amber-400 text-slate-950
- Secondary: border-2 border-amber-400 text-amber-400
- Danger: bg-red-500/20 text-red-300

## 💾 Mock Data Structure

### **Artists:**
```javascript
{
  id: number,
  stage_name: string,
  genres: string,
  price_per_hour: string,
  rating_avg: string,
  avatar_url: string,
  bio: string,
  experience_years: number,
  location: string
}
```

### **Bookings:**
```javascript
{
  id: number,
  event_title: string,
  customer_name: string / artist_name: string,
  start_time: string,
  status: "pending" | "confirmed" | "completed" | "cancelled",
  price: number,
  location: string
}
```

### **Availability:**
```javascript
{
  id: number,
  date: string,
  start_time: string,
  end_time: string,
  is_booked: boolean
}
```

### **Reviews:**
```javascript
{
  id: number,
  rating: number (1-5),
  comment: string,
  customer_name: string
}
```

## 🚀 Cách chạy project

### **Requirements:**
- .NET 8.0 SDK
- Browser hiện đại (Chrome, Firefox, Edge)

### **Chạy development:**

```bash
cd StageFlow/StageFlow
dotnet run
```

Truy cập: `https://localhost:5001` hoặc `http://localhost:5000`

### **Build production:**

```bash
dotnet publish -c Release
```

## 📱 Responsive Design

- **Mobile**: < 768px (1 column layout)
- **Tablet**: 768px - 1024px (2 columns)
- **Desktop**: > 1024px (3 columns)

Sử dụng Tailwind breakpoints: `sm:`, `md:`, `lg:`

## 🔐 Authentication (Mock)

Hiện tại sử dụng localStorage để mock authentication:

```javascript
// Login/Register lưu user vào localStorage
localStorage.setItem('stageflow_user', JSON.stringify(user));

// Check auth
const user = JSON.parse(localStorage.getItem('stageflow_user'));

// Logout
localStorage.removeItem('stageflow_user');
```

**Test accounts:**
- Customer: bất kỳ email nào (không chứa "artist")
- Artist: email chứa "artist" (vd: artist@email.com)
- Admin: (cần implement riêng)

## 🎯 Tính năng cần backend (Future Integration)

### **API Endpoints cần thiết:**

1. **Authentication**
   - POST `/api/auth/register`
   - POST `/api/auth/login`
   - POST `/api/auth/logout`

2. **Artists**
   - GET `/api/artists` (list + filter)
   - GET `/api/artists/{id}` (detail)
   - GET `/api/artists/{id}/availability`
   - GET `/api/artists/{id}/reviews`

3. **Bookings**
   - POST `/api/bookings` (create)
   - GET `/api/bookings/my` (customer)
   - GET `/api/bookings/artist` (artist)
   - PUT `/api/bookings/{id}/status` (accept/reject)
   - DELETE `/api/bookings/{id}` (cancel)

4. **Availability**
   - GET `/api/availability/artist`
   - POST `/api/availability` (create)
   - DELETE `/api/availability/{id}`

5. **Reviews**
   - POST `/api/reviews`
   - GET `/api/reviews/artist/{artistId}`

6. **Admin**
   - GET `/api/admin/users`
   - GET `/api/admin/bookings`
   - GET `/api/admin/logs`
   - GET `/api/admin/stats`

## 📝 Notes

- Tất cả form validation hiện tại là HTML5 basic validation
- Không có error handling cho API calls (vì đang dùng mock)
- Images sử dụng placeholder từ via.placeholder.com
- Không có authentication middleware (cần implement với backend)
- Chưa có payment integration
- Chưa có real-time notifications

## 🛠️ Customization

### **Thay đổi màu sắc:**
Sửa trong `main.css` và update các class TailwindCSS

### **Thêm tính năng mới:**
1. Tạo file .cshtml trong Pages/
2. Tạo file .cshtml.cs tương ứng
3. Tạo file .js trong wwwroot/js/
4. Update navigation links

### **Thêm mock data:**
Sửa các mock arrays trong các file .js tương ứng

## 📄 License

This is a demo/learning project.

---

**Developed by:** StageFlow Team
**Version:** 1.0.0
**Last Updated:** January 2025

