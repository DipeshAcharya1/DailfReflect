window.QuillInterop = {

    initQuill: function (elementId, dotNetRef, content) {

        const container = document.getElementById(elementId);
        if (!container) return;

        // 🔥 ALWAYS recreate
        container.innerHTML = "";

        const quill = new Quill(container, {
            theme: 'snow',
            modules: {
                toolbar: [
                    ['bold', 'italic', 'underline'],
                    [{ header: [1, 2, 3, false] }],
                    ['link', 'list']
                ]
            }
        });

        if (content) {
            quill.root.innerHTML = content;
        }

        quill.on('text-change', function () {
            dotNetRef.invokeMethodAsync(
                'UpdateDescription',
                quill.root.innerHTML
            );
        });
    }
};
