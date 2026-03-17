/**
 * Converts a hex-encoded image string (e.g. "0xFF D8 FF...") to a data URL.
 * Returns null when the data is too short or invalid.
 */
export function hexToImageSrc(hex: string | undefined | null): string | null {
  if (!hex) return null;
  const cleaned = hex.replace(/\s/g, '');
  const hexData = cleaned.startsWith('0x') || cleaned.startsWith('0X') ? cleaned.slice(2) : cleaned;
  if (hexData.length < 16) return null;

  try {
    const bytes = new Uint8Array(hexData.length / 2);
    for (let i = 0; i < hexData.length; i += 2) {
      bytes[i / 2] = parseInt(hexData.substring(i, i + 2), 16);
    }

    let mimeType = 'image/png';
    if (bytes[0] === 0xff && bytes[1] === 0xd8) mimeType = 'image/jpeg';
    else if (bytes[0] === 0x47 && bytes[1] === 0x49) mimeType = 'image/gif';
    else if (bytes[0] === 0x52 && bytes[1] === 0x49) mimeType = 'image/webp';

    let binary = '';
    bytes.forEach((b) => (binary += String.fromCharCode(b)));
    return `data:${mimeType};base64,${btoa(binary)}`;
  } catch {
    return null;
  }
}
