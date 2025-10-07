// Js variable and function to keep track of the current modal. Allows blazor to programmatically open and close the modal.
// TODO: Add a namespace for this?

var currentModal = null;
function openModal(modalId) {

    currentModal = new bootstrap.Modal(document.getElementById(modalId), {
        keyboard: false,
        backdrop: 'static',
    });

    currentModal.show();

}

function closeModal() {

    currentModal.hide();

    var modalBackdrop = document.querySelector('.modal-backdrop');

    if (modalBackdrop) {
        modalBackdrop.remove();
    }
}


function logout() {
    var logout_form = document.getElementById("logoutForm");

    if (logout_form) {
        logout_form.submit();
    }
}

window.getScrollInfo = function (element) {
    if (!element) {
        return {
            isAtBottom: false,
            scrollTop: 0,
            scrollHeight: 0,
            clientHeight: 0
        };
    }

    const scrollTop = element.scrollTop;
    const scrollHeight = element.scrollHeight;
    const clientHeight = element.clientHeight;

    // Consider "at bottom" when within 10 pixels of the bottom
    const isAtBottom = scrollTop + clientHeight >= scrollHeight - 10;

    return {
        isAtBottom: isAtBottom,
        scrollTop: scrollTop,
        scrollHeight: scrollHeight,
        clientHeight: clientHeight
    };
};

function handleNavClick(event) {
    // Check if the clicked element is the exit drop button or its container
    var target = event.target;
    var isExitDropButton = false;

    // Check if the clicked element is the exit drop button or within the exit drop area
    while (target && target !== event.currentTarget) {
        if (target.classList.contains('exit-link') ||
            target.classList.contains('nav-exit-drop') ||
            target.closest('.nav-exit-drop')) {
            isExitDropButton = true;
            break;
        }
        target = target.parentElement;
    }

    // If it's not the exit drop button, close the mobile menu
    if (!isExitDropButton) {
        document.querySelector('.navbar-toggler').click();
    }
}

window.trackEvent = function (eventName, eventParams) {
    if (typeof gtag === "function") {
        gtag('event', eventName, eventParams || {});
        console.log("GA Event Sent:", eventName, eventParams);
    } else {
        console.error("gtag not defined");
    }
};

// PDF Download functionality
window.downloadPdf = function (base64String, fileName) {
    // Convert base64 to blob
    const byteCharacters = atob(base64String);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    const blob = new Blob([byteArray], { type: 'application/pdf' });

    // Create download link
    const link = document.createElement('a');
    link.href = window.URL.createObjectURL(blob);
    link.download = fileName;

    // Trigger download
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    // Clean up
    window.URL.revokeObjectURL(link.href);
};
function printSection(elementId) {
    const content = document.getElementById(elementId).innerHTML;
    const printWindow = window.open("", "", "width=800,height=600");
    printWindow.document.write(`
        <html>
            <head>
                <title>Print</title>
                <style>
                    body { font-family: Arial, sans-serif; font-size: 12px; }
                    @page { size: A4; margin: 1in; }
                </style>
            </head>
            <body>${content}</body>
        </html>
    `);
    printWindow.document.close();
    printWindow.focus();
    printWindow.print();
    printWindow.close();
}
