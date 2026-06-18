function LogIn() {
    //controllo della validità della sessione
    if (sessionStorage.getItem('authToken') == '' || sessionStorage.getItem('authToken') == null) {

        sessionStorage.clear();
        rimuoviNavbarEsistente();

        //console.log(errore);
        alert("Sessione scaduta");
        window.location.href = 'index.html';
    }
}
LogIn();
const token = sessionStorage.getItem('authToken');
function popolaclienti(){
    $.ajax({
        url: "https://localhost:5047/api/clienti",
        type: "GET",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function(risultato) {
            let contenutoSelect = '<option value="">Selezionare un cliente</option>';
            for(let [idx, item] of risultato.entries()) {
                contenutoSelect += `
                    <option value="${item.cod}">${item.nom} ${item.cog}</option>
                `;
            }
            $("#input-cli").html(contenutoSelect);
        },
        error: function(errore) {
            console.log(errore);
            alert("Sono in errore!");
        }
    });
}

function salva(){
    let cli = $("#input-cli").val();
    let tar = $("#input-targ").val();
    let mod = $("#input-mode").val();
    let mar = $("#input-marc").val();
    let ann = $("#input-anno").val();
    let pre = $("#input-prez").val();
    let sta = $("#input-stat").val();
    if(cli.trim() == ""){
        alert("Attenzione, selezionare un cliente.");
        $("#input-cli").focus();
        return;
    }

    if(tar.trim() == ""){
        alert("Attenzione,il campo Targa non può essere vuoto.");
        $("#input-targa").focus();
        return;
    }

    let interv = {
        targa: tar,
        modello: mod,
        marca: mar,
        anno: parseInt(ann) || 0,
        prezzo: parseFloat(pre) || 0,
        stato: sta,
        cliRif: {
        cod: cli,
        }
    }
    $.ajax({
        url: "https://localhost:5047/api/interventi",
        type: "POST",
        data: JSON.stringify(interv),
        contentType: "application/json",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function() {
            alert("Inserimento effettuato con successo.");
            window.location.href = "lista_interventi.html";
        },
        error: function(errore) {
            console.log(errore);
            console.log(JSON.stringify(interv));
            alert("Sono in errore!");
        }
    }); 
}

popolaclienti();