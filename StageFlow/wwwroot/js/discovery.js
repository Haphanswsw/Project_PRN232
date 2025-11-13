// Mock data
const mockArtists = [
  {
    id: 1,
    stage_name: "Nhạc sĩ Vàng",
    genres: "Pop, Ballad",
    price_per_hour: "500.000",
    rating_avg: "4.9",
    avatar_url: "https://via.placeholder.com/300x300/fbbf24/000000?text=Artist+1",
  },
  {
    id: 2,
    stage_name: "DJ Thảo",
    genres: "Electronic, Hip Hop",
    price_per_hour: "1.000.000",
    rating_avg: "4.8",
    avatar_url: "https://via.placeholder.com/300x300/f59e0b/000000?text=DJ+Thao",
  },
  {
    id: 3,
    stage_name: "Ca sĩ Minh",
    genres: "Rock, Alternative",
    price_per_hour: "700.000",
    rating_avg: "4.7",
    avatar_url: "https://via.placeholder.com/300x300/fbbf24/000000?text=Singer+Minh",
  },
  {
    id: 4,
    stage_name: "Pianist Linh",
    genres: "Classical, Jazz",
    price_per_hour: "800.000",
    rating_avg: "5.0",
    avatar_url: "https://via.placeholder.com/300x300/f59e0b/000000?text=Pianist",
  },
  {
    id: 5,
    stage_name: "Band Rock N Roll",
    genres: "Rock, Metal",
    price_per_hour: "1.500.000",
    rating_avg: "4.6",
    avatar_url: "https://via.placeholder.com/300x300/fbbf24/000000?text=Rock+Band",
  },
  {
    id: 6,
    stage_name: "Ca sĩ Hương",
    genres: "Ballad, Pop",
    price_per_hour: "600.000",
    rating_avg: "4.9",
    avatar_url: "https://via.placeholder.com/300x300/f59e0b/000000?text=Singer+Huong",
  },
];

function renderArtists(artists) {
  const grid = document.getElementById("artistsGrid");
  grid.innerHTML = artists
    .map(
      (artist) => `
    <a href="/ArtistDetail?id=${artist.id}" class="group bg-slate-800/50 border border-slate-700 rounded-2xl overflow-hidden hover:border-amber-400/50 transition-all duration-300 card-hover transform hover:scale-105">
      <div class="relative h-48 overflow-hidden">
        <img src="${artist.avatar_url}" alt="${artist.stage_name}" class="w-full h-full object-cover group-hover:scale-110 transition-transform duration-300">
      </div>
      <div class="p-6">
        <h3 class="text-xl font-bold mb-2 group-hover:text-amber-400 transition-colors">${artist.stage_name}</h3>
        <p class="text-slate-400 text-sm mb-3">${artist.genres}</p>
        <div class="flex justify-between items-center mb-4">
          <span class="text-amber-400 font-semibold">★${artist.rating_avg}</span>
          <span class="text-slate-300 font-semibold">${artist.price_per_hour} VNĐ/h</span>
        </div>
        <button class="w-full py-2 bg-amber-400/20 text-amber-400 rounded-lg hover:bg-amber-400 hover:text-slate-950 transition-all duration-300">
          Xem chi tiết
        </button>
      </div>
    </a>
  `,
    )
    .join("");
}

document.addEventListener("DOMContentLoaded", () => {
  renderArtists(mockArtists);
  console.log("[StageFlow] Discovery page loaded with artists");
});

