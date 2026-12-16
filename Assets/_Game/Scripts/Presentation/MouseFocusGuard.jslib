mergeInto(LibraryManager.library, {
    CarMatch_InstallMouseFocusGuard__proxy: 'sync',
    CarMatch_InstallMouseFocusGuard__sig: 'v',
    CarMatch_InstallMouseFocusGuard: function () {
        var canvas = Module['canvas'];
        if (Module['carMatchMouseGuard']) return;
        var guard = Module['carMatchMouseGuard'] = { pending: false };

        var pressed = false;
        var interrupted = false;
        function cancel() {
            guard.pending = false;
            if (!pressed) return;
            pressed = false;
            interrupted = true;
            // Unity không nhận mouseup ở tab khác. Nhả ngoài vùng UI ngay
            // trong capture, trước khi Unity xử lý blur và xóa trạng thái.
            var rect = canvas.getBoundingClientRect();
            canvas.dispatchEvent(new MouseEvent('mouseup', {
                bubbles: true, view: window, button: 0, buttons: 0,
                clientX: rect.left - 32, clientY: rect.top - 32
            }));
        }
        function blur(event) {
            if (event.target === window || event.target === canvas) cancel();
        }
        function visibility() {
            if (document.hidden) cancel();
        }
        function down(event) {
            if (event.button !== 0 || document.hidden || !event.isTrusted ||
                (event.sourceCapabilities && event.sourceCapabilities.firesTouchEvents)) return;
            pressed = true;
            interrupted = false;
            guard.pending = true;
        }
        function up(event) {
            if (event.button !== 0 || !event.isTrusted) return;
            pressed = false;
            interrupted = false;
            // Giữ lần nhấn nhanh nếu down và up cùng đến giữa hai frame.
        }
        function move(event) {
            // Khi mất mouseup, cả hover buttons=0 cũng có thể khôi phục
            // nút cũ. Nhấn thật tiếp theo luôn đi qua ngay, kể cả khi thiếu up.
            if (event.target === canvas && (!event.pointerType || event.pointerType === 'mouse') &&
                (interrupted || (!pressed && (event.buttons & 1))))
                event.stopPropagation();
        }

        window.addEventListener('blur', blur, true);
        document.addEventListener('visibilitychange', visibility, true);
        canvas.addEventListener('mousedown', down, true);
        window.addEventListener('mouseup', up, true);
        window.addEventListener('pointermove', move, true);
        window.addEventListener('mousemove', move, true);
        Module.deinitializers.push(function () {
            window.removeEventListener('blur', blur, true);
            document.removeEventListener('visibilitychange', visibility, true);
            canvas.removeEventListener('mousedown', down, true);
            window.removeEventListener('mouseup', up, true);
            window.removeEventListener('pointermove', move, true);
            window.removeEventListener('mousemove', move, true);
            delete Module['carMatchMouseGuard'];
        });
    },

    CarMatch_TakeMousePress__proxy: 'sync',
    CarMatch_TakeMousePress__sig: 'i',
    CarMatch_TakeMousePress: function () {
        var guard = Module['carMatchMouseGuard'];
        if (!guard || !guard.pending) return 0;
        guard.pending = false;
        return 1;
    }
});
