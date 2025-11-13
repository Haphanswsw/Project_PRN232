// Main JavaScript file for StageFlow
console.log('[StageFlow] Main.js loaded');

// Check if user is logged in (mock implementation)
function checkAuth() {
    const user = localStorage.getItem('stageflow_user');
    return user ? JSON.parse(user) : null;
}

// Save user to localStorage (mock implementation)
function saveUser(user) {
    localStorage.setItem('stageflow_user', JSON.stringify(user));
}

// Logout function
function logout() {
    localStorage.removeItem('stageflow_user');
    window.location.href = '/';
}

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN').format(amount) + ' VNĐ';
}

// Format date
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('vi-VN', {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    });
}

// Show toast notification
function showToast(message, type = 'success') {
    const toast = document.createElement('div');
    toast.className = `fixed top-4 right-4 px-6 py-4 rounded-lg text-white z-50 animate-slide-up ${
        type === 'success' ? 'bg-green-500' : 'bg-red-500'
    }`;
    toast.textContent = message;
    document.body.appendChild(toast);
    
    setTimeout(() => {
        toast.remove();
    }, 3000);
}

