// Get artist ID from URL
const urlParams = new URLSearchParams(window.location.search);
const artistId = urlParams.get("id") || 1;

const mockArtistDetail = {
  id: 1,
  stage_name: "Nhạc sĩ Vàng",
  genres: "Pop, Ballad, Soul",
  price_per_hour: 500000,
  rating_avg: 4.9,
  avatar_url: "https://via.placeholder.com/200x200/fbbf24/000000?text=Artist",
  bio: "Tôi là một ca sĩ chuyên nghiệp với 10+ năm kinh nghiệm trong lĩnh vực âm nhạc.",
  experience_years: 10,
  location: "Hà Nội",
};

const mockAvailability = [
  { id: 1, date: "2025-01-15", start_time: "19:00", end_time: "22:00", is_booked: false },
  { id: 2, date: "2025-01-16", start_time: "18:00", end_time: "21:00", is_booked: false },
  { id: 3, date: "2025-01-17", start_time: "20:00", end_time: "23:00", is_booked: false },
  { id: 4, date: "2025-01-18", start_time: "19:00", end_time: "22:00", is_booked: false },
  { id: 5, date: "2025-01-19", start_time: "17:00", end_time: "20:00", is_booked: false },
];

const mockReviews = [
  { id: 1, rating: 5, comment: "Rất tuyệt vời! Nghệ sĩ chuyên nghiệp.", customer_name: "Nguyễn A" },
  { id: 2, rating: 5, comment: "Hoàn hảo cho sự kiện của chúng tôi.", customer_name: "Trần B" },
  { id: 3, rating: 4, comment: "Tốt, giọng hát hay và nhiệt tình.", customer_name: "Lê C" },
  { id: 4, rating: 5, comment: "Sẽ tiếp tục book lần sau!", customer_name: "Phạm D" },
];

let selectedSlot = null;

function renderAvailability() {
  const slotsContainer = document.getElementById("availableSlots");
  const availableSlots = mockAvailability.filter((s) => !s.is_booked);

  slotsContainer.innerHTML = availableSlots
    .map(
      (slot) => `
    <button onclick="selectSlot(${slot.id}, '${slot.date}', '${slot.start_time}', '${slot.end_time}')" 
            class="p-3 bg-slate-700/50 border-2 border-slate-600 rounded-lg hover:border-amber-400 hover:bg-amber-400/20 transition-all duration-300 slot-btn" data-slot-id="${slot.id}">
      <div class="text-sm text-slate-400">${formatDateShort(slot.date)}</div>
      <div class="font-semibold">${slot.start_time} - ${slot.end_time}</div>
    </button>
  `,
    )
    .join("");
}

function formatDateShort(dateString) {
  const date = new Date(dateString);
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' });
}

function renderReviews() {
  const reviewsList = document.getElementById("reviewsList");
  reviewsList.innerHTML = mockReviews
    .map(
      (review) => `
    <div class="border-l-4 border-amber-400 pl-6 py-4">
      <div class="flex items-center gap-2 mb-2">
        <span class="text-amber-400">${"★".repeat(review.rating)}${"☆".repeat(5 - review.rating)}</span>
      </div>
      <p class="text-slate-300">"${review.comment}"</p>
      <p class="text-slate-500 text-sm mt-2">- ${review.customer_name}</p>
    </div>
  `,
    )
    .join("");
}

function selectSlot(id, date, startTime, endTime) {
  selectedSlot = { id, date, startTime, endTime };
  document.getElementById("bookBtn").disabled = false;
  document.getElementById("bookBtn").textContent = "Đặt lịch ngay";

  // Update active state
  document.querySelectorAll(".slot-btn").forEach((btn) => {
    btn.classList.remove("border-amber-400", "bg-amber-400/20");
    btn.classList.add("border-slate-600");
  });
  
  const selectedBtn = document.querySelector(`[data-slot-id="${id}"]`);
  if (selectedBtn) {
    selectedBtn.classList.add("border-amber-400", "bg-amber-400/20");
    selectedBtn.classList.remove("border-slate-600");
  }

  console.log("[StageFlow] Slot selected:", selectedSlot);
}

document.getElementById("bookBtn")?.addEventListener("click", () => {
  if (!selectedSlot) return;

  const hours = 3; // Example duration
  const totalPrice = mockArtistDetail.price_per_hour * hours;

  document.getElementById("modalArtistName").textContent = mockArtistDetail.stage_name;
  document.getElementById("modalTime").textContent = `${selectedSlot.date} ${selectedSlot.startTime} - ${selectedSlot.endTime}`;
  document.getElementById("modalPrice").textContent = totalPrice.toLocaleString() + " VNĐ";

  document.getElementById("bookingModal").classList.remove("hidden");
});

function closeBookingModal() {
  document.getElementById("bookingModal").classList.add("hidden");
}

function submitBooking() {
  const eventTitle = document.getElementById("eventTitle").value;
  const eventLocation = document.getElementById("eventLocation").value;
  
  if (!eventTitle || !eventLocation) {
    alert("Vui lòng điền đầy đủ thông tin!");
    return;
  }
  
  console.log("[StageFlow] Booking submitted");
  alert("Yêu cầu đặt lịch đã được gửi thành công!");
  document.getElementById("bookingModal").classList.add("hidden");
  
  setTimeout(() => {
    window.location.href = "/MyBookings";
  }, 1000);
}

document.addEventListener("DOMContentLoaded", () => {
  document.getElementById("stageName").textContent = mockArtistDetail.stage_name;
  document.getElementById("genres").textContent = mockArtistDetail.genres;
  document.getElementById("rating").textContent = `(${mockArtistDetail.rating_avg} - 120 đánh giá)`;
  document.getElementById("bio").textContent = mockArtistDetail.bio;
  document.getElementById("price").textContent = (mockArtistDetail.price_per_hour / 1000).toFixed(0) + "K";
  document.getElementById("location").textContent = mockArtistDetail.location;
  document.getElementById("artistAvatar").src = mockArtistDetail.avatar_url;

  renderAvailability();
  renderReviews();
  console.log("[StageFlow] Artist detail page loaded");
});

