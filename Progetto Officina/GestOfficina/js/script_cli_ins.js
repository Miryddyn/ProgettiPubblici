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

function salva(){
    //let cod = "-";
    let nom = $("#input-nome").val();
    let cog = $("#input-cogn").val();
    let ind = $("#input-indi").val();
    let tel = $("#input-tele").val();
    let ema = $("#input-emai").val(); 
    let token = sessionStorage.getItem('authToken')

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

    // console.log(cli);
    // console.log(JSON.stringify(cli));

     $.ajax(
        {
            url: "https://localhost:5047/api/clienti",
            type:"POST",
            data: JSON.stringify(cli),
            contentType: "application/json",
            headers: {
                "X-Tunnel-Skip-AntiPhishing-Page": "true",
                "Access-Control-Allow-Origin": document.location.origin,
                'Authorization': 'Bearer ' + token
            },
            success:function(){
                alert("Inserimento effettuato con successo.");
                window.location.href="index.html"
            },
            error: function(errore){
                sessionStorage,clear();
                alert("Errore nell'inserimento");
                console.log(errore);
            }
        }
    );

   
}