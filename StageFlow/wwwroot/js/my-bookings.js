const mockMyBookings = [
  {
    id: 1,
    event_title: "Tiệc sinh nhật",
    artist_name: "Nhạc sĩ Vàng",
    start_time: "2025-01-15 19:00",
    status: "pending",
    price: 1500000,
    location: "Quán cafe 123, Hà Nội"
  },
  {
    id: 2,
    event_title: "Đám cưới",
    artist_name: "DJ Thảo",
    start_time: "2025-01-20 18:00",
    status: "confirmed",
    price: 3000000,
    location: "Trung tâm tiệc cưới ABC"
  },
  {
    id: 3,
    event_title: "Sự kiện công ty",
    artist_name: "Ca sĩ Minh",
    start_time: "2024-12-20 19:00",
    status: "completed",
    price: 2100000,
    location: "Khách sạn XYZ"
  },
  {
    id: 4,
    event_title: "Tiệc tất niên",
    artist_name: "Pianist Linh",
    start_time: "2024-12-31 20:00",
    status: "completed",
    price: 2400000,
    location: "Nhà hàng Riverside"
  },
];

let currentTab = "pending";
let selectedBookingId = null;

function renderBookings() {
  const bookingsList = document.getElementById("bookingsList");
  const filtered = mockMyBookings.filter((b) => b.status === currentTab);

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
          <p class="text-slate-400 mb-1">Nghệ sĩ: <span class="text-slate-300">${booking.artist_name}</span></p>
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
    pending: "Chờ xác nhận",
    confirmed: "Đã xác nhận",
    completed: "Đã hoàn thành",
    cancelled: "Đã hủy",
  };
  return texts[status] || status;
}

function getActionButtons(booking) {
  if (booking.status === "pending" || booking.status === "confirmed") {
    return '<button onclick="cancelBooking(' + booking.id + ')" class="px-4 py-2 bg-red-500/20 text-red-300 rounded-lg hover:bg-red-500/40 transition-all">Hủy Booking</button>';
  }
  if (booking.status === "completed") {
    return '<button onclick="openReviewModal(' + booking.id + ')" class="px-4 py-2 bg-amber-400/20 text-amber-400 rounded-lg hover:bg-amber-400/40 transition-all">Viết Đánh giá</button>';
  }
  return "";
}

function cancelBooking(id) {
  console.log("[StageFlow] Cancelling booking:", id);
  if (confirm("Bạn có chắc muốn hủy booking này?")) {
    alert("Đã hủy booking!");
    location.reload();
  }
}

function openReviewModal(bookingId) {
  selectedBookingId = bookingId;
  const starsContainer = document.getElementById("ratingStars");
  starsContainer.innerHTML = Array.from(
    { length: 5 },
    (_, i) => `
    <button type="button" onclick="setRating(${i + 1})" class="text-3xl transition-colors duration-200 hover:text-amber-400 text-slate-600 star-btn" data-star="${i + 1}">★</button>
  `,
  ).join("");
  document.getElementById("reviewModal").classList.remove("hidden");
}

function closeReviewModal() {
  document.getElementById("reviewModal").classList.add("hidden");
}

let selectedRating = 0;

function setRating(rating) {
  selectedRating = rating;
  document.querySelectorAll(".star-btn").forEach((btn, idx) => {
    if (idx < rating) {
      btn.classList.add("text-amber-400");
      btn.classList.remove("text-slate-600");
    } else {
      btn.classList.remove("text-amber-400");
      btn.classList.add("text-slate-600");
    }
  });
}

function submitReview() {
  const comment = document.getElementById("reviewComment").value;
  
  if (selectedRating === 0) {
    alert("Vui lòng chọn số sao đánh giá!");
    return;
  }
  
  console.log("[StageFlow] Review submitted:", { bookingId: selectedBookingId, rating: selectedRating, comment });
  alert("Đánh giá của bạn đã được gửi!");
  document.getElementById("reviewModal").classList.add("hidden");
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
  console.log("[StageFlow] My bookings page loaded");
});

