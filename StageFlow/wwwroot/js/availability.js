let availabilitySlots = [];

async function loadAvailabilities() {
  try {
    const token = document.cookie.split(';').find(c => c.trim().startsWith('auth_token='))?.split('=')[1];

    const response = await fetch('http://localhost:5293/api/ArtistAvailabilities/my', {
      method: 'GET',
      headers: {
        'Authorization': `Bearer ${token}`
      }
    });

    if (response.ok) {
      const data = await response.json();
      availabilitySlots = data;
      console.log("[StageFlow] Loaded availabilities:", availabilitySlots);
    } else {
      console.error("[StageFlow] Failed to load availabilities:", response.status);
      availabilitySlots = [];
    }
  } catch (error) {
    console.error("[StageFlow] Error loading availabilities:", error);
    availabilitySlots = [];
  }

  renderAvailabilityList();
}

function renderAvailabilityList() {
  const container = document.getElementById("availabilityList");

  console.log("[StageFlow] Rendering slots:", availabilitySlots);

  if (availabilitySlots.length === 0) {
    container.innerHTML = '<p class="text-center text-slate-400 py-8">Chưa có lịch rảnh nào</p>';
    return;
  }

  container.innerHTML = availabilitySlots
    .map(
      (slot) => `
    <div class="flex justify-between items-center bg-slate-700/50 rounded-lg p-4 border border-slate-600 hover:border-amber-400/50 transition-all">
      <div>
        <p class="font-semibold text-lg">${formatDate(slot.date)}</p>
        <p class="text-slate-400">${slot.startTime} - ${slot.endTime}</p>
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

async function deleteSlot(id) {
  console.log("[StageFlow] Deleting slot:", id);
  if (confirm("Bạn có chắc muốn xóa lịch rảnh này?")) {
    try {
      const token = document.cookie.split(';').find(c => c.trim().startsWith('auth_token='))?.split('=')[1];

      const response = await fetch(`http://localhost:5293/api/ArtistAvailabilities/my/${id}`, {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${token}`
        }
      });

      if (response.ok) {
        alert("Đã xóa lịch rảnh thành công!");
        await loadAvailabilities(); // Reload the list
      } else {
        alert("Có lỗi xảy ra khi xóa lịch rảnh. Vui lòng thử lại.");
        console.error("[StageFlow] Delete failed:", response.status);
      }
    } catch (error) {
      console.error("[StageFlow] Error deleting slot:", error);
      alert("Có lỗi kết nối. Vui lòng thử lại sau.");
    }
  }
}

document.getElementById("addAvailabilityForm")?.addEventListener("submit", async (e) => {
  e.preventDefault();

  const date = document.getElementById("availDate").value;
  const startTime = document.getElementById("startTime").value;
  const endTime = document.getElementById("endTime").value;

  console.log("[StageFlow] Adding availability:", { date, startTime, endTime });

  try {
    const token = document.cookie.split(';').find(c => c.trim().startsWith('auth_token='))?.split('=')[1];

    const response = await fetch('http://localhost:5293/api/ArtistAvailabilities/my', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({
        Date: date,
        StartTime: startTime,
        EndTime: endTime
      })
    });

    if (response.ok) {
      alert("Đã thêm lịch rảnh thành công!");

      // Reset form
      e.target.reset();

      // Reload the availability list
      await loadAvailabilities();
    } else {
      const errorData = await response.json();
      console.error("[StageFlow] Add failed:", errorData);
      alert("Có lỗi xảy ra khi thêm lịch rảnh: " + (errorData.message || "Vui lòng thử lại."));
    }
  } catch (error) {
    console.error("[StageFlow] Error adding availability:", error);
    alert("Có lỗi kết nối. Vui lòng thử lại sau.");
  }
});

document.addEventListener("DOMContentLoaded", () => {
  loadAvailabilities();
  console.log("[StageFlow] Availability page loaded");
});
