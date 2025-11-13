const mockStats = {
  revenue: 25000000,
  pendingCount: 5,
  rating: 4.8,
};

const mockPendingBookings = [
  { id: 1, event_title: "Tiệc sinh nhật", customer_name: "Nguyễn Văn A", event_date: "2025-01-15", start_time: "19:00", price: 1500000 },
  { id: 2, event_title: "Sự kiện công ty", customer_name: "Trần Thị B", event_date: "2025-01-16", start_time: "18:00", price: 2000000 },
  { id: 3, event_title: "Đám cưới", customer_name: "Lê Văn C", event_date: "2025-01-18", start_time: "17:00", price: 3000000 },
];

const mockUpcomingBookings = [
  { id: 1, event_title: "Đám cưới", customer_name: "Phạm Văn D", event_date: "2025-01-20", start_time: "19:00", price: 3000000 },
  { id: 2, event_title: "Hội thảo", customer_name: "Hoàng Thị E", event_date: "2025-01-22", start_time: "14:00", price: 1800000 },
];

function renderPendingBookings() {
  const container = document.getElementById("pendingBookings");
  
  if (mockPendingBookings.length === 0) {
    container.innerHTML = '<p class="text-center text-slate-400 py-8">Không có yêu cầu nào</p>';
    return;
  }
  
  container.innerHTML = mockPendingBookings
    .map(
      (booking) => `
    <div class="bg-slate-700/50 rounded-lg p-4 border border-slate-600 hover:border-amber-400/50 transition-all">
      <div class="flex justify-between items-start mb-3">
        <div>
          <h3 class="font-semibold text-lg">${booking.event_title}</h3>
          <p class="text-slate-400 text-sm">Khách: ${booking.customer_name}</p>
          <p class="text-slate-400 text-sm">Ngày: ${booking.event_date} ${booking.start_time}</p>
        </div>
        <span class="text-amber-400 font-bold">${booking.price.toLocaleString()} VNĐ</span>
      </div>
      <div class="flex gap-2">
        <button onclick="acceptBooking(${booking.id})" class="flex-1 px-3 py-2 bg-green-500/20 text-green-300 rounded hover:bg-green-500/40 transition-all text-sm">Chấp nhận</button>
        <button onclick="rejectBooking(${booking.id})" class="flex-1 px-3 py-2 bg-red-500/20 text-red-300 rounded hover:bg-red-500/40 transition-all text-sm">Từ chối</button>
      </div>
    </div>
  `,
    )
    .join("");
}

function renderUpcomingBookings() {
  const container = document.getElementById("upcomingBookings");
  
  if (mockUpcomingBookings.length === 0) {
    container.innerHTML = '<p class="text-center text-slate-400 py-8">Không có lịch diễn nào</p>';
    return;
  }
  
  container.innerHTML = mockUpcomingBookings
    .map(
      (booking) => `
    <div class="bg-slate-700/50 rounded-lg p-4 border border-slate-600 hover:border-amber-400/50 transition-all">
      <div class="flex justify-between items-start">
        <div>
          <h3 class="font-semibold text-lg">${booking.event_title}</h3>
          <p class="text-slate-400 text-sm">Khách: ${booking.customer_name}</p>
          <p class="text-slate-400 text-sm">Ngày: ${booking.event_date} ${booking.start_time}</p>
        </div>
        <span class="text-amber-400 font-bold">${booking.price.toLocaleString()} VNĐ</span>
      </div>
    </div>
  `,
    )
    .join("");
}

function acceptBooking(id) {
  console.log("[StageFlow] Accepting booking:", id);
  alert("Đã chấp nhận booking!");
  location.reload();
}

function rejectBooking(id) {
  console.log("[StageFlow] Rejecting booking:", id);
  if (confirm("Bạn có chắc muốn từ chối booking này?")) {
    alert("Đã từ chối booking!");
    location.reload();
  }
}

document.addEventListener("DOMContentLoaded", () => {
  document.getElementById("monthlyRevenue").textContent = mockStats.revenue.toLocaleString() + " VNĐ";
  document.getElementById("pendingCount").textContent = mockStats.pendingCount;
  document.getElementById("avgRating").textContent = mockStats.rating;

  renderPendingBookings();
  renderUpcomingBookings();
  console.log("[StageFlow] Artist dashboard loaded");
});

