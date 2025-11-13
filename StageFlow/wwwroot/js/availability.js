const mockAvailabilitySlots = [
  { id: 1, date: "2025-01-15", start_time: "19:00", end_time: "22:00" },
  { id: 2, date: "2025-01-16", start_time: "18:00", end_time: "21:00" },
  { id: 3, date: "2025-01-17", start_time: "20:00", end_time: "23:00" },
  { id: 4, date: "2025-01-18", start_time: "19:00", end_time: "22:00" },
  { id: 5, date: "2025-01-19", start_time: "17:00", end_time: "20:00" },
];

function renderAvailabilityList() {
  const container = document.getElementById("availabilityList");
  
  if (mockAvailabilitySlots.length === 0) {
    container.innerHTML = '<p class="text-center text-slate-400 py-8">Chưa có lịch rảnh nào</p>';
    return;
  }
  
  container.innerHTML = mockAvailabilitySlots
    .map(
      (slot) => `
    <div class="flex justify-between items-center bg-slate-700/50 rounded-lg p-4 border border-slate-600 hover:border-amber-400/50 transition-all">
      <div>
        <p class="font-semibold text-lg">${formatDate(slot.date)}</p>
        <p class="text-slate-400">${slot.start_time} - ${slot.end_time}</p>
      </div>
      <button onclick="deleteSlot(${slot.id})" class="px-4 py-2 bg-red-500/20 text-red-300 rounded-lg hover:bg-red-500/40 transition-all">
        Xóa
      </button>
    </div>
  `,
    )
    .join("");
}

function formatDate(dateString) {
  const date = new Date(dateString);
  return date.toLocaleDateString('vi-VN', { 
    weekday: 'long',
    year: 'numeric', 
    month: 'long', 
    day: 'numeric' 
  });
}

function deleteSlot(id) {
  console.log("[StageFlow] Deleting slot:", id);
  if (confirm("Bạn có chắc muốn xóa lịch rảnh này?")) {
    alert("Đã xóa lịch rảnh!");
    location.reload();
  }
}

document.getElementById("addAvailabilityForm")?.addEventListener("submit", (e) => {
  e.preventDefault();
  
  const date = document.getElementById("availDate").value;
  const startTime = document.getElementById("startTime").value;
  const endTime = document.getElementById("endTime").value;
  
  console.log("[StageFlow] Adding availability:", { date, startTime, endTime });
  
  alert("Đã thêm lịch rảnh thành công!");
  
  // Reset form
  e.target.reset();
  
  // Reload to show new slot
  location.reload();
});

document.addEventListener("DOMContentLoaded", () => {
  renderAvailabilityList();
  console.log("[StageFlow] Availability page loaded");
});

