// Authentication form handling
document.getElementById("loginForm")?.addEventListener("submit", (e) => {
  e.preventDefault();
  console.log("[StageFlow] Login submitted");
  
  const email = document.getElementById("email").value;
  const password = document.getElementById("password").value;
  
  // Mock authentication - in real app, this would call an API
  const mockUser = {
    id: 1,
    email: email,
    name: "User Demo",
    role: email.includes("artist") ? "artist" : "customer"
  };
  
  localStorage.setItem("stageflow_user", JSON.stringify(mockUser));
  
  setTimeout(() => {
    if (mockUser.role === "artist") {
      window.location.href = "/ArtistDashboard";
    } else {
      window.location.href = "/Discovery";
    }
  }, 500);
});

document.getElementById("registerForm")?.addEventListener("submit", (e) => {
  e.preventDefault();
  const role = document.querySelector('input[name="role"]:checked')?.value;
  const fullName = document.getElementById("fullName").value;
  const email = document.getElementById("email").value;
  const phone = document.getElementById("phone").value;
  
  console.log("[StageFlow] Register submitted with role:", role);

  // Mock registration
  const mockUser = {
    id: Math.floor(Math.random() * 1000),
    email: email,
    name: fullName,
    phone: phone,
    role: role
  };
  
  localStorage.setItem("stageflow_user", JSON.stringify(mockUser));

  setTimeout(() => {
    if (role === "artist") {
      window.location.href = "/ArtistDashboard";
    } else {
      window.location.href = "/Discovery";
    }
  }, 500);
});

