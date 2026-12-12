import { useEffect, useRef } from 'react';
import { api } from '../api/client';
// A scanner is a keyboard that types a whole code in a few milliseconds and sometimes presses Enter.
// Nothing in the text tells a scan from typing, so the gap between keystrokes does.
const SCAN_GAP_MS = 45;
const SCAN_MIN_LENGTH = 6;
// How long the keys have to be quiet before the code is taken as complete.
const SCAN_IDLE_MS = 60;
// Two attempts at the same code inside this window are one scan, not two items.
const SCAN_DUPLICATE_MS = 600;

/**
 * Turns a text box into a barcode target. Hand the two handlers to the input, pass what to do with a
 * matched item, and typing by hand is left alone: it keeps whatever search the screen does.
 */
export function useBarcodeScanner(onItem, onMiss) {
    const scan = useRef({ lastAt: 0, keys: 0, timer: null, attempted: '', handledAt: 0 });

    useEffect(() => () => clearTimeout(scan.current.timer), []);

    async function scanBarcode(raw) {
        const barcode = String(raw ?? '').trim();
        const now = typeof performance !== 'undefined' ? performance.now() : Date.now();
        if (!barcode || scan.current.attempted === barcode || now - scan.current.handledAt < SCAN_DUPLICATE_MS) {
            return;
        }
        scan.current.attempted = barcode;
        try {
            const item = await api.itemByBarcode(barcode);
            await onItem(item);
            scan.current.keys = 0;
            scan.current.attempted = '';
            scan.current.handledAt = now;
        }
        catch {
            // No exact match: the caller decides. Adding the first partial match would be the wrong medicine.
            onMiss?.(barcode);
        }
    }

    function onScanChange(event) {
        const now = typeof performance !== 'undefined' ? performance.now() : Date.now();
        const gap = now - scan.current.lastAt;
        scan.current.lastAt = now;
        scan.current.keys = gap <= SCAN_GAP_MS ? scan.current.keys + 1 : 1;
        if (scan.current.keys < SCAN_MIN_LENGTH) {
            return;
        }
        const value = event.target.value;
        clearTimeout(scan.current.timer);
        scan.current.timer = setTimeout(() => void scanBarcode(value), SCAN_IDLE_MS);
    }

    function onScanKeyDown(event) {
        if (event.key === 'Enter') {
            event.preventDefault();
            clearTimeout(scan.current.timer);
            void scanBarcode(event.target.value);
        }
    }

    return { onScanChange, onScanKeyDown };
}
