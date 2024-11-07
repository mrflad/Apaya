export async function downloadFileFromStream(fileName, contentStreamReference) {
    const arrayBuffer = await contentStreamReference.arrayBuffer();

    const blob = new Blob([arrayBuffer], { type: 'application/pdf' });
    const url = URL.createObjectURL(blob);
    window.open(url);

    //const anchorElement = document.createElement('a');
    //anchorElement.href = url;
    //anchorElement.download = fileName ?? '';
    //anchorElement.click();
    //anchorElement.remove();

    URL.revokeObjectURL(url);
}

export async function exportStream(fileName, contentStreamReference) {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
}

export function triggerPrintPage() {
    setTimeout(function () {
        window.print();
    }, 1000);
}

export function showAlert(message) {
    alert(message);
}

export function closeIncidentAccidentPreviewModal() {
    $('#incidentAccidentPreviewModaldata').modal('hide');
}

export function closePreviewModalImportV2() {
    $('#incidentAccidentPreviewModalImportV2').modal('toggle');
}
