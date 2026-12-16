mergeInto(LibraryManager.library, {
    CarMatch_InstallMouseFocusGuard__proxy: 'sync',
    CarMatch_InstallMouseFocusGuard__sig: 'v',
    CarMatch_InstallMouseFocusGuard: function () {
        var canvas = Module['canvas'];
        if (Module['carMatchMouseGuard']) return;
        Module['carMatchMouseGuard'] = true;

        var waitForDown = false;
        function blur() { waitForDown = true; }
        function visibility() {
            if (document.hidden) blur();
        }
        function down(event) {
            if (event.button === 0 && !document.hidden &&
                (!event.pointerType || event.pointerType === 'mouse'))
                waitForDown = false;
        }
        function move(event) {
            // Sau blur, Unity có thể suy ra nhấn mới từ buttons của mousemove.
            // Chỉ chặn kéo cũ trên canvas, vẫn chuyển tiếp hover, nhả và touch.
            if (waitForDown && event.target === canvas && (event.buttons & 1) &&
                (!event.pointerType || event.pointerType === 'mouse'))
                event.stopPropagation();
        }

        // Nhả ở tab khác có thể không gửi mouseup. Chỉ down mới mở khóa.
        var press = window.PointerEvent ? 'pointerdown' : 'mousedown';
        window.addEventListener('blur', blur);
        canvas.addEventListener('blur', blur);
        document.addEventListener('visibilitychange', visibility);
        canvas.addEventListener(press, down, true);
        window.addEventListener('pointermove', move, true);
        window.addEventListener('mousemove', move, true);
        Module.deinitializers.push(function () {
            window.removeEventListener('blur', blur);
            canvas.removeEventListener('blur', blur);
            document.removeEventListener('visibilitychange', visibility);
            canvas.removeEventListener(press, down, true);
            window.removeEventListener('pointermove', move, true);
            window.removeEventListener('mousemove', move, true);
            delete Module['carMatchMouseGuard'];
        });
    }
});
