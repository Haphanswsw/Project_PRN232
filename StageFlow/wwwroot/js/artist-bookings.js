const mockBookings = [
  {
    id: 1,
    event_title: "Tiệc sinh nhật",
    customer_name: "Nguyễn Văn A",
    start_time: "2025-01-15 19:00",
    status: "pending",
    price: 1500000,
    location: "Hà Nội"
  },
  {
    id: 2,
    event_title: "Đám cưới",
    customer_name: "Trần Thị B",
    start_time: "2025-01-20 18:00",
    status: "confirmed",
    price: 3000000,
    location: "TP.HCM"
  },
  {
    id: 3,
    event_title: "Sự kiện công ty",
    customer_name: "Lê Văn C",
    start_time: "2024-12-20 19:00",
    status: "completed",
    price: 2100000,
    location: "Đà Nẵng"
  },
  {
    id: 4,
    event_title: "Hội thảo",
    customer_name: "Phạm Văn D",
    start_time: "2024-12-15 14:00",
    status: "cancelled",
    price: 1800000,
    location: "Hà Nội"
  },
];

let currentTab = "pending";

function renderBookings() {
  const bookingsList = document.getElementById("bookingsList");
  const filtered = mockBookings.filter((b) => b.status === currentTab);

  if (filtered.length === 0) {
    bookingsList.innerHTML = '<p class="text-center text-slate-400 py-12">Không có booking nào</p>';
    return;
  }

  bookingsList.innerHTML = filtered
    .map(
      (booking) => `
    <div class="bg-slate-800/50 border border-slate-700 rounded-xl p-6 hover:border-amber-400/50 transition-all">
      <div class="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
        <div class="flex-1">
          <h3 class="text-xl font-semibold mb-2">${booking.event_title}</h3>
          <p class="text-slate-400 mb-1">Khách hàng: <span class="text-slate-300">${booking.customer_name}</span></p>
          <p class="text-slate-400 mb-1">Địa điểm: <span class="text-slate-300">${booking.location}</span></p>
          <p class="text-slate-400 mb-3">Thời gian: <span class="text-slate-300">${booking.start_time}</span></p>
          <span class="badge-${booking.status}">${getStatusText(booking.status)}</span>
        </div>
        <div class="text-right">
          <p class="text-2xl font-bold text-amber-400 mb-4">${booking.price.toLocaleString()} VNĐ</p>
          ${getActionButtons(booking)}
        </div>
      </div>
    </div>
  `,
    )
    .join("");
}

function getStatusText(status) {
  const texts = {
    pending: "Chờ duyệt",
    confirmed: "Đã xác nhận",
    completed: "Đã hoàn thành",
    cancelled: "Đã hủy",
  };
  return texts[status] || status;
}

function getActionButtons(booking) {
  if (booking.status === "pending") {
    return `
      <div class="flex gap-2">
        <button onclick="acceptBooking(${booking.id})" class="px-4 py-2 bg-green-500/20 text-green-300 rounded-lg hover:bg-green-500/40 transition-all">Chấp nhận</button>
        <button onclick="rejectBooking(${booking.id})" class="px-4 py-2 bg-red-500/20 text-red-300 rounded-lg hover:bg-red-500/40 transition-all">Từ chối</button>
      </div>
    `;
  }
  if (booking.status === "confirmed") {
    return '<button onclick="cancelBooking(' + booking.id + ')" class="px-4 py-2 bg-red-500/20 text-red-300 rounded-lg hover:bg-red-500/40 transition-all">Hủy Booking</button>';
  }
  return "";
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

function cancelBooking(id) {
  console.log("[StageFlow] Cancelling booking:", id);
  if (confirm("Bạn có chắc muốn hủy booking này?")) {
    alert("Đã hủy booking!");
    location.reload();
  }
}

document.querySelectorAll(".tab-btn").forEach((btn) => {
  btn.addEventListener("click", function () {
    document.querySelectorAll(".tab-btn").forEach((b) => {
      b.classList.remove("border-amber-400", "text-amber-400");
      b.classList.add("border-transparent", "text-slate-400");
    });
    this.classList.add("border-amber-400", "text-amber-400");
    this.classList.remove("border-transparent", "text-slate-400");

    currentTab = this.dataset.tab;
    renderBookings();
  });
});

document.addEventListener("DOMContentLoaded", () => {
  renderBookings();
  console.log("[StageFlow] Artist bookings page loaded");
});

