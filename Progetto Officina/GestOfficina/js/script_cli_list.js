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

function stampaTabella() {
    const authData = sessionStorage.getItem('tipoUtente');
    $.ajax(
        {
            url: "http://localhost:5047/api/clienti",
            type: "GET",
            headers: {
                "X-Tunnel-Skip-AntiPhishing-Page": "true",
                "Access-Control-Allow-Origin": document.location.origin,
                'Authorization': 'Bearer ' + token
            },
            success: function(risultato){
                //console.log(risultato);
                let contenuto = '';
                for(let [idx,item] of risultato.entries()){
                    contenuto += `
                    <tr>
                            <td>${item.nom}</td>
                            <td>${item.cog}</td>
                            <td>${item.ind}</td>
                            <td>${item.tel}</td>
                            <td>${item.ema}</td>
                            <td>`
                if (authData!="CUSTOMER"){
                    contenuto+=`<button 
                                    type="button" 
                                    class="btn btn-warning"
                                    onclick="modifica('${item.codice}')">✏️</button>`
                                    }
                if (authData=="ADMIN"){
                    contenuto+=`<button 
                                    type="button" 
                                    class="btn btn-danger" 
                                    alt="Elimina" 
                                    onclick="elimina('${item.codice}')">❌</button>
                            </td>`
                }
        contenuto+=`</tr>`;
                }
                $("#contenuto-tabella").html(contenuto);
            },
            error: function(errore){
                console.log(errore);
                alert("Sono in errore!");
            }
        }
    );
}

function elimina(varcodice){
    $.ajax({
        url: `http://localhost:5047/api/clienti/${varcodice}`,
        type: "DELETE",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success:function(){
            alert("Operazione effettuata con successo.");
            stampaTabella();
        },
           error: function(errore){
                console.log(errore);
                alert("Sono in errore!");
           }

    })
}

function modifica(varcodice){
    $.ajax({
        url: `http://localhost:5047/api/clienti/${varcodice}`,
        type:"GET",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function(risultato){

            $("#update-nome").val(risultato.nom);
            $("#update-cogn").val(risultato.cog);
            $("#update-indi").val(risultato.ind);
            $("#update-tele").val(risultato.tel);
            $("#update-emai").val(risultato.ema);

            $("#puls-salva").data("codice", varcodice);

            $("#modaleAggiornamento").modal("show");

        },
        error: function(errore){
            console.log(errore);
            alert("Sono in errore");
        },

    })

}

function effettuaModifica(btnSalva){

    let cod = $(btnSalva).data("codice");
    //console.log(codice);

    let nom = $("#update-nome").val();
    let cog = $("#update-cogn").val();
    let ind = $("#update-indi").val();
    let tel = $("#update-tele").val();
    let ema = $("#update-emai").val();

    if(nom.trim() == ""){
        alert("Attenzione,il campo Nome non può essere vuoto.");
        $("#input-nome").focus();
        return;
    }
    if(cog.trim() == ""){
        alert("Attenzione,il campo Cognome non può essere vuoto.");
        $("#input-cogn").focus();
        return;
    }

    let cli = {
        //cod,
        nom,
        cog,
        ind,
        tel,
        ema
    };

    $.ajax({
        url: `http://localhost:5047/api/clienti/${cod}`,
        type: "PUT",
        data: JSON.stringify(cli),
        contentType:"application/json",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success:function(){
            alert("Salvataggio avvenuto con successo!");
            console.log(JSON.stringify(cli));
            stampaTabella();
            $("#modaleAggiornamento").modal("hide");
        },
        error: function(xhr, status, error){
            console.error('Errore nella chiamata:', error);
            console.log(JSON.stringify(cli));
            alert("Errore nella chiamata: " + error);

            //window.location.href = "GestioneErrore.html";

        },

    })

}

stampaTabella();

