
function jatekoldalravitel(id){
    fetch(`api/jatekOldal/${id}`)
    .then(response => response.json())
    .then( data => {

        
    })
    .catch(hiba => console.log("hiba:",hiba))
}