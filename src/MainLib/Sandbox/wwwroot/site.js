// Shows an alert
function showAlert(message) {
    alert(message);
}

function throwError() {
    throw new Error("An error occurred in the site.js");
}

// Returns browser info
function getBrowserInfo() {
    return `Browser: ${navigator.userAgent}`;
}
