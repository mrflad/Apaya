export async function sharePhotos(dataUris, fileNames) {
    try {
        const files = [];

        if (dataUris && dataUris.length > 0) {
            for (let i = 0; i < dataUris.length; i++) {
                const response = await fetch(dataUris[i]);
                const blob = await response.blob();
                const file = new File([blob], fileNames[i], { type: 'image/png' });
                files.push(file);
            }
        }

        if (navigator.share && files.length > 0) {
            const shareData = { files: files };

            if (navigator.canShare && navigator.canShare(shareData)) {
                await navigator.share(shareData);
            } else {
                alert("Browser tidak mendukung share foto.");
            }
        } else {
            alert("Tidak ada foto untuk dibagikan.");
        }

    } catch (error) {
        console.error('Error sharing photos:', error);
        if (error.name !== 'AbortError') {
            alert("Gagal membagikan foto: " + error.message);
        }
    }
}

export async function shareText(message) {
    try {
        if (navigator.share) {
            await navigator.share({
                text: message
            });
        } else if (navigator.clipboard && navigator.clipboard.writeText) {
            await navigator.clipboard.writeText(message);
            alert("Text telah disalin ke clipboard!");
        } else {
            alert(message);
        }
    } catch (error) {
        console.error('Error sharing text:', error);
        if (error.name !== 'AbortError') {
            alert("Gagal membagikan text: " + error.message);
        }
    }
}

export function showAlert(message) {
    alert(message);
}