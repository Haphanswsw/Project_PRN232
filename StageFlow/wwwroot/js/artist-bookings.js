// Artist Bookings Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    // Handle tab switching - initial state is set by Razor, just handle clicks
    const tabButtons = document.querySelectorAll('.tab-btn');

    // Add click handlers to tab buttons for navigation
    tabButtons.forEach(button => {
        button.addEventListener('click', function(e) {
            e.preventDefault();
            const tabName = this.getAttribute('data-tab');

            // Navigate to the tab (server-side rendering)
            if (tabName) {
                window.location.href = `?tab=${tabName}`;
            }
        });
    });
});

// Additional helper functions can be added here

function showSuccessMessage(message) {
    // You can implement toast notifications here if needed
    console.log('Success:', message);
}

function showErrorMessage(message) {
    // You can implement error notifications here if needed
    console.log('Error:', message);
}
