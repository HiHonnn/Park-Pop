mergeInto(LibraryManager.library, {
    CarMatch_InstallMouseFocusGuard__proxy: 'sync',
    CarMatch_InstallMouseFocusGuard__sig: 'v',
    CarMatch_InstallMouseFocusGuard: function () {
        var canvas = Module['canvas'];
        if (Module['carMatchMouseGuard']) return;
        var guard = Module['carMatchMouseGuard'] = { pending: false };

        // Ghi mốc ngay trong DOM, kể cả khi trình duyệt ngừng gọi frame Unity.
        guard.flags = (document.hasFocus() ? 0 : 1) | (document.hidden ? 2 : 0);
        guard.edges = [];
        function flag(mask, on) {
            var next = on ? guard.flags | mask : guard.flags & ~mask;
            if (next === guard.flags) return;
            guard.flags = next;
            guard.edges.push(Math.floor(performance.now() * 1000) * 8 + next + 4);
        }
        function focus(event) {
            if (event.target === window || event.target === canvas) flag(1, false);
        }
        function wake(event) {
            if (event.isTrusted && !document.hidden) flag(1, false);
        }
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
            if (event.target === window) flag(1, true);
            if (event.target === window || event.target === canvas) cancel();
        }
        function visibility() {
            flag(2, document.hidden);
            if (document.hidden) cancel();
            else flag(1, !document.hasFocus());
        }
        function down(event) {
            if (event.button !== 0 || document.hidden || !event.isTrusted ||
                (event.sourceCapabilities && event.sourceCapabilities.firesTouchEvents)) return;
            wake(event);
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

        window.addEventListener('focus', focus, true);
        canvas.addEventListener('pointerdown', wake, true);
        window.addEventListener('blur', blur, true);
        document.addEventListener('visibilitychange', visibility, true);
        canvas.addEventListener('mousedown', down, true);
        window.addEventListener('mouseup', up, true);
        window.addEventListener('pointermove', move, true);
        window.addEventListener('mousemove', move, true);
        Module.deinitializers.push(function () {
            window.removeEventListener('focus', focus, true);
            canvas.removeEventListener('pointerdown', wake, true);
            window.removeEventListener('blur', blur, true);
            document.removeEventListener('visibilitychange', visibility, true);
            canvas.removeEventListener('mousedown', down, true);
            window.removeEventListener('mouseup', up, true);
            window.removeEventListener('pointermove', move, true);
            window.removeEventListener('mousemove', move, true);
            delete Module['carMatchMouseGuard'];
        });
    },

    CarMatch_ReadClock__proxy: 'sync',
    CarMatch_ReadClock__sig: 'd',
    CarMatch_ReadClock: function () {
        var guard = Module['carMatchMouseGuard'];
        if (guard.edges.length) return guard.edges.shift();
        return Math.floor(performance.now() * 1000) * 8 + guard.flags;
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
