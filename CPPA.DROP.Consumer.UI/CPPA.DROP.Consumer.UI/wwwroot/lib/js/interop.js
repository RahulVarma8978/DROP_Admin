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