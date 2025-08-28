window.onload = function () {
    window.previewImage = function (input) {
        if (input.files && input.files[0]) {
            var reader = new FileReader();

            reader.onload = function (e) {
                var imgElement = document.getElementById('img1');
                if (imgElement) {
                    imgElement.src = e.target.result;
                    imgElement.style.width = "100px";
                    imgElement.style.height = "100px";
                    imgElement.style.borderRadius = "50%";
                    imgElement.style.objectFit = "cover";
                } else {
                    console.error("Elemento img não encontrado. Verifique o ID.");
                }
            };

            reader.readAsDataURL(input.files[0]);
        } else {
            console.error("Nenhum arquivo selecionado.");
        }
    };
};

window.onload = function () {
    window.previewImage = function (input) {
        if (input.files && input.files[0]) {
            var reader = new FileReader();

            reader.onload = function (e) {
                var imgElement = document.getElementById('img2');
                if (imgElement) {
                    imgElement.src = e.target.result;
                } else {
                    console.error("Elemento img não encontrado. Verifique o ID.");
                }
            };

            reader.readAsDataURL(input.files[0]);
        } else {
            console.error("Nenhum arquivo selecionado.");
        }
    };
};