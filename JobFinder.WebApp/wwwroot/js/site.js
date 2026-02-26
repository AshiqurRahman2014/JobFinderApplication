// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const TOAST_MESSAGE_TYPE = {
    SUCCESS: 'success',
    ERROR: 'red',
    INFO: 'info',
    WARNING : 'warning'
}
const showToastMessage = (message, type) => {
    let bgColor = "green";
    switch (type) {
        case TOAST_MESSAGE_TYPE.SUCCESS:
            bgColor = "green";
            break;
        case TOAST_MESSAGE_TYPE.ERROR:
            bgColor = "red";
            break;
        case TOAST_MESSAGE_TYPE.INFO:
            bgColor = "blue";
            break;
        default:
            bgColor = "#f39c12 ";
            break;
    }
    Toastify({
        text: message,
        duration: 3000, // Display duration in milliseconds (3 seconds)
        close: true, // Show the close button
        gravity: "top", // Position: top or bottom
        position: "right", // Position: left, center, or right
        stopOnFocus: true, // Prevents dismissing of toast on hover
        style: {
            background: "linear-gradient(to right, #00b09b, #96c93d)", // Custom background color
        },
        onClick: function () { } // Callback after click
    }).showToast();
}

const getAndDisplayMessage = () => {
    if (infoMessage) {
        showToastMessage(infoMessage, TOAST_MESSAGE_TYPE.INFO);
    } else if (successMessage) {
        showToastMessage(successMessage, TOAST_MESSAGE_TYPE.SUCCESS);
    } else if (errorMessage) {
        showToastMessage(errorMessage, TOAST_MESSAGE_TYPE.ERROR);
    } else if (warningMessage) {
        showToastMessage(warningMessage, TOAST_MESSAGE_TYPE.WARNING);
    }
}

getAndDisplayMessage();