const mockUsers = [
  { id: 1, name: "Nguyễn Văn A", email: "nguyenvana@gmail.com", role: "customer", status: "active", created_at: "2024-01-15" },
  { id: 2, name: "Nhạc sĩ Vàng", email: "artist1@gmail.com", role: "artist", status: "active", created_at: "2024-02-20" },
  { id: 3, name: "Trần Thị B", email: "tranthib@gmail.com", role: "customer", status: "active", created_at: "2024-03-10" },
  { id: 4, name: "DJ Thảo", email: "djthao@gmail.com", role: "artist", status: "active", created_at: "2024-03-25" },
  { id: 5, name: "Lê Văn C", email: "levanc@gmail.com", role: "customer", status: "inactive", created_at: "2024-04-05" },
];

const mockBookingsAdmin = [
  { id: 1, customer: "Nguyễn Văn A", artist: "Nhạc sĩ Vàng", event_title: "Tiệc sinh nhật", date: "2025-01-15", status: "pending", price: 1500000 },
  { id: 2, customer: "Trần Thị B", artist: "DJ Thảo", event_title: "Đám cưới", date: "2025-01-20", status: "confirmed", price: 3000000 },
  { id: 3, customer: "Lê Văn C", artist: "Ca sĩ Minh", event_title: "Sự kiện công ty", date: "2024-12-20", status: "completed", price: 2100000 },
];

const mockLogs = [
  { id: 1, action: "User Login", user: "Nguyễn Văn A", timestamp: "2025-01-13 10:30:25", status: "success" },
  { id: 2, action: "Booking Created", user: "Trần Thị B", timestamp: "2025-01-13 11:15:00", status: "success" },
  { id: 3, action: "Artist Registration", user: "DJ Thảo", timestamp: "2025-01-13 14:20:10", status: "success" },
  { id: 4, action: "Failed Login", user: "Unknown", timestamp: "2025-01-13 15:45:30", status: "failed" },
];

let currentAdminTab = "users";

function renderUsersTable() {
  const container = document.getElementById("usersTable");
  container.innerHTML = `
    <table class="w-full text-left">
      <thead class="border-b border-slate-600">
        <tr>
          <th class="pb-3 text-slate-400">ID</th>
          <th class="pb-3 text-slate-400">Tên</th>
          <th class="pb-3 text-slate-400">Email</th>
          <th class="pb-3 text-slate-400">Vai trò</th>
          <th class="pb-3 text-slate-400">Trạng thái</th>
          <th class="pb-3 text-slate-400">Ngày tạo</th>
          <th class="pb-3 text-slate-400">Hành động</th>
        </tr>
      </thead>
      <tbody>
        ${mockUsers.map(user => `
          <tr class="border-b border-slate-700 hover:bg-slate-700/30 transition-colors">
            <td class="py-4">${user.id}</td>
            <td class="py-4">${user.name}</td>
            <td class="py-4">${user.email}</td>
            <td class="py-4">
              <span class="px-2 py-1 rounded ${user.role === 'artist' ? 'bg-amber-400/20 text-amber-400' : 'bg-blue-400/20 text-blue-400'} text-xs">
                ${user.role}
              </span>
            </td>
            <td class="py-4">
              <span class="px-2 py-1 rounded ${user.status === 'active' ? 'bg-green-400/20 text-green-400' : 'bg-red-400/20 text-red-400'} text-xs">
                ${user.status}
              </span>
            </td>
            <td class="py-4">${user.created_at}</td>
            <td class="py-4">
              <button class="text-amber-400 hover:text-amber-300 text-sm">Chi tiết</button>
            </td>
          </tr>
        `).join('')}
      </tbody>
    </table>
  `;
}

function renderBookingsTable() {
  const container = document.getElementById("bookingsTable");
  container.innerHTML = `
    <table class="w-full text-left">
      <thead class="border-b border-slate-600">
        <tr>
          <th class="pb-3 text-slate-400">ID</th>
          <th class="pb-3 text-slate-400">Khách hàng</th>
          <th class="pb-3 text-slate-400">Nghệ sĩ</th>
          <th class="pb-3 text-slate-400">Sự kiện</th>
          <th class="pb-3 text-slate-400">Ngày</th>
          <th class="pb-3 text-slate-400">Trạng thái</th>
          <th class="pb-3 text-slate-400">Giá</th>
        </tr>
      </thead>
      <tbody>
        ${mockBookingsAdmin.map(booking => `
          <tr class="border-b border-slate-700 hover:bg-slate-700/30 transition-colors">
            <td class="py-4">${booking.id}</td>
            <td class="py-4">${booking.customer}</td>
            <td class="py-4">${booking.artist}</td>
            <td class="py-4">${booking.event_title}</td>
            <td class="py-4">${booking.date}</td>
            <td class="py-4">
              <span class="badge-${booking.status}">${booking.status}</span>
            </td>
            <td class="py-4 text-amber-400 font-semibold">${booking.price.toLocaleString()} VNĐ</td>
          </tr>
        `).join('')}
      </tbody>
    </table>
  `;
}

function renderLogsTable() {
  const container = document.getElementById("logsTable");
  container.innerHTML = mockLogs.map(log => `
    <div class="bg-slate-700/50 rounded-lg p-4 border border-slate-600 hover:border-amber-400/50 transition-all">
      <div class="flex justify-between items-start">
        <div>
          <p class="font-semibold">${log.action}</p>
          <p class="text-slate-400 text-sm">User: ${log.user}</p>
          <p class="text-slate-400 text-sm">Time: ${log.timestamp}</p>
        </div>
        <span class="px-2 py-1 rounded text-xs ${log.status === 'success' ? 'bg-green-400/20 text-green-400' : 'bg-red-400/20 text-red-400'}">
          ${log.status}
        </span>
      </div>
    </div>
  `).join('');
}

document.querySelectorAll(".tab-btn").forEach((btn) => {
  btn.addEventListener("click", function () {
    // Update tab buttons
    document.querySelectorAll(".tab-btn").forEach((b) => {
      b.classList.remove("border-amber-400", "text-amber-400");
      b.classList.add("border-transparent", "text-slate-400");
    });
    this.classList.add("border-amber-400", "text-amber-400");
    this.classList.remove("border-transparent", "text-slate-400");

    // Hide all tab contents
    document.querySelectorAll(".tab-content").forEach((content) => {
      content.classList.add("hidden");
    });

    // Show selected tab content
    const tabName = this.dataset.tab;
    document.getElementById(`${tabName}-tab`).classList.remove("hidden");
    
    currentAdminTab = tabName;
  });
});

document.addEventListener("DOMContentLoaded", () => {
  renderUsersTable();
  renderBookingsTable();
  renderLogsTable();
  console.log("[StageFlow] Admin dashboard loaded");
});

