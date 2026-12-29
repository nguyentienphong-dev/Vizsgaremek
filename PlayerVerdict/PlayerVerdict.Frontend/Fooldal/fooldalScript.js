const API = "https://localhost:7241";

function jatekFelhozas(id) {
    fetch(`${API}/api/jatekOldal/${id}`)
        .then(response => response.json())
        .then(data => {
            console.log("ASDSADSDASDASD");

            const kiadakasiEv = document.querySelector("#kiadakasi-ev");
            const fejlesztoCeg = document.querySelector("#fejleszto-ceg");
            const kiadoCeg = document.querySelector("#kiado-ceg");

            const gameCover = document.querySelector(".game-cover");
            const gameTitle = document.querySelector(".game-title");

            const ratingStars = document.querySelector(".rating-stars");
            const ratingValue = document.querySelector(".rating-value");

            const gameDescription = document.querySelector(".game-description");

            const gameTags = document.querySelector(".game-tags");

            
            console.log(kiadakasiEv);
            kiadakasiEv.innerHTML() = ``;
            fejlesztoCeg.innerHTML() = ``;
            kiadoCeg.innerHTML() = ``;

            gameCover.innerHTML() = `<img src=" " alt=" ">`;
            gameTitle.innerHTML() = ``;

            ratingStars.innerHTML() = ``;
            ratingValue.innerHTML() = ``;

            gameDescription.innerHTML() = ``;

            gameTags.innerHTML() = ``;


            kiadakasiEv.innerHTML() = `${data.jatekMegjelenesiEv}`;
            fejlesztoCeg.innerHTML() = `${data.fejleszto.fejlesztoNev}`;
            kiadoCeg.innerHTML() = `${data.kiado.kiadoNev}`;

            gameCover.innerHTML() = `<img src="${data.jatekKepUrl}" alt="${data.jatekNev}">`;
            gameTitle.innerHTML() = `${data.jatekNev}`;

            ratingStars.innerHTML() = ``;
            ratingValue.innerHTML() = ``;

            gameDescription.innerHTML() = `${data.jatekLeiras}`;

            data.kategoriak.forEach(kategoria => {
                gameTags.innerHTML() += `<span>${kategoria.kategoriaNev}</span>`;
            });

        })
        .catch(hiba => console.log("hiba:", hiba))
}