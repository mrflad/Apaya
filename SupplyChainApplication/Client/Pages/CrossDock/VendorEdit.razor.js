export function showAlert(message) {
    alert(message);
}
export function preventNonNumericInput(elementId) {
    const input = document.getElementById(elementId);
    if (!input) return;

    input.addEventListener("keypress", function (e) {
        const char = String.fromCharCode(e.which);
        // Only allow digits (0–9)
        if (!/[0-9]/.test(char)) {
            e.preventDefault();
        }
    });
}
