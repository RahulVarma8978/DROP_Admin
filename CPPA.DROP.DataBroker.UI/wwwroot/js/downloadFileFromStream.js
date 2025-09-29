window.downloadFileFromStream = async function (fileName, contentStreamReference) {
    const stream = await contentStreamReference.stream();
    const reader = stream.getReader();
    const chunks = [];

    while (true) {
        const { done, value } = await reader.read();
        if (done) break;
        chunks.push(value);
    }

    const blob = new Blob(chunks);
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
};
window.openPdfFromStream = async function (streamRef) { const arrayBuffer = await streamRef.arrayBuffer(); const blob = new Blob([arrayBuffer], { type: 'application/pdf' }); const url = URL.createObjectURL(blob); window.open(url, '_blank'); };