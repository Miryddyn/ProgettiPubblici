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
    $.ajax({
        url: "http://localhost:5047/api/interventi",
        type: "GET",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function (risultato) {

            let contenuto = '';
            for (let [idx, item] of risultato.entries()) {

                dataIngresso = new Date(item.dataIngresso);
                let giorno = dataIngresso.getDate().toString().padStart(2, '0');
                let mese = (dataIngresso.getMonth() + 1).toString().padStart(2, '0');
                let anno = dataIngresso.getFullYear();
                let orario = dataIngresso.getHours().toString().padStart(2, '0') + ":" + dataIngresso.getMinutes().toString().padStart(2, '0');
                let dataFormattata = `${giorno}/${mese}/${anno} ${orario}`;

                contenuto += `
                    <tr>
                            <td>${item.targa}</td>
                            <td>${item.modello}</td>
                            <td>${item.marca}</td>
                            <td>${item.anno}</td>
                            <td>${item.prezzo}</td>
                            <td>${item.stato}</td>
                            <td>${dataFormattata}</td>
                            <td>${item.cliRif.nom} ${item.cliRif.cog}</td>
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
        error: function (errore) {
            console.log(errore);
            alert("Sono in errore!");
        }
    }
    );
}
function verificaTarga(){
    let targa = $("#search-targ").val().toUpperCase();
    console.log(targa);
    if (targa!=''){
        $("#contenuto-tabella").html('');
        cercaPerTarga(targa);
    }
    else{
        alert("Inserire una targa valida");
    }

}

function cercaPerTarga(vartarga) {
    const authData = sessionStorage.getItem('tipoUtente');
    $.ajax({
        url: `http://localhost:5047/api/InterventiPerTarga/${vartarga}`,
        type: "GET",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function (risultato) {

            let contenuto = '';
            for (let [idx, item] of risultato.entries()) {

                dataIngresso = new Date(item.dataIngresso);
                let giorno = dataIngresso.getDate().toString().padStart(2, '0');
                let mese = (dataIngresso.getMonth() + 1).toString().padStart(2, '0');
                let anno = dataIngresso.getFullYear();
                let orario = dataIngresso.getHours().toString().padStart(2, '0') + ":" + dataIngresso.getMinutes().toString().padStart(2, '0');
                let dataFormattata = `${giorno}/${mese}/${anno} ${orario}`;

                contenuto += `
                    <tr>
                            <td>${item.targa}</td>
                            <td>${item.modello}</td>
                            <td>${item.marca}</td>}
                            <td>${item.anno}</td>
                            <td>${item.prezzo}</td>
                            <td>${item.stato}</td>
                            <td>${dataFormattata}</td>
                            <td>${item.cliRif.nom} ${item.cliRif.cog}</td>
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
        error: function (errore) {
            console.log(errore);
            alert("Sono in errore!");
        }
    }
    );
}


function popolaclienti(varcodice) {
    $.ajax({
        url: "http://localhost:5047/api/clienti",
        type: "GET",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
       success: function (risultato) {
            let contenutoSelect = '<option value="">Selezionare un cliente</option>';
            let strSelected = "";
            for (let [idx, item] of risultato.entries()) {
                if (item.cod == varcodice) {
                    strSelected = ` selected`;
                }
                else {
                    strSelected = "";
                }
                contenutoSelect += `
                    <option value="${item.cod}"${strSelected}>${item.nom} ${item.cog}</option>
                `;
            }

            $("#update-cli").html(contenutoSelect);

        },
        error: function (errore) {
            console.log(errore);
            alert("Sono in errore!");
        }
    });
}

function elimina(varcodice) {
    $.ajax({
        url: `http://localhost:5047/api/interventi/${varcodice}`,
        type: "DELETE",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function () {
            alert("Operazione effettuata con successo.");
            stampaTabella();
        },
        error: function (errore) {
            console.log(errore);
            alert("Sono in errore!");
        }
    })
}

function modifica(varcodice) {
    $.ajax({
        url: `http://localhost:5047/api/interventi/${varcodice}`,
        type: "GET",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function (risultato) {

            popolaclienti(risultato.cliRif.cod);

            $("#update-targ").val(risultato.targa);
            $("#update-mode").val(risultato.modello);
            $("#update-marc").val(risultato.marca);
            $("#update-anno").val(risultato.anno);
            $("#update-prez").val(risultato.prezzo);
            $("#update-stat").val(risultato.stato);
            $("#puls-salva").data("codice", varcodice);


            $("#modaleAggiornamento").modal("show");

        },
        error: function (errore) {
            console.log(errore);
            alert("Sono in errore");
        },

    })

}

function effettuaModifica(btnSalva) {

    let codice = $(btnSalva).data("codice");

    //console.log(codice);

    let targa = $("#update-targ").val();
    let modello = $("#update-mode").val();
    let marca = $("#update-marc").val();
    let anno = $("#update-anno").val();
    let prezzo = $("#update-prez").val();
    let stato = $("#update-stat").val();

    if (targa.trim() == "") {
        alert("Attenzione,il campo Targa non può essere vuoto.");
        $("#update-targ").focus();
        return;
    }
    if (modello.trim() == "") {
        alert("Attenzione,il campo Modello non può essere vuoto.");
        $("#update-mode").focus();
        return;
    }

    let interv = {
        codice,
        targa,
        modello,
        marca,
        anno,
        prezzo,
        stato,
        cliRif: {
            cod: $("#update-cli").val(),
        }
    };

    $.ajax({
        url: `http://localhost:5047/api/interventi/${codice}`,
        type: "PUT",
        data: JSON.stringify(interv),
        contentType: "application/json",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin,
            'Authorization': 'Bearer ' + token
        },
        success: function () {
            alert("Salvataggio avvenuto con successo!");
            console.log(JSON.stringify(interv));
            stampaTabella();
            $("#modaleAggiornamento").modal("focuson=false");
            $("#modaleAggiornamento").modal("hide");
        },
        error: function (xhr, status, error) {
            console.error('Errore nella chiamata:', error);
            console.log(JSON.stringify(interv));
            alert("Errore nella chiamata: " + error);
        },

    })

}

stampaTabella();