function LogIn() {
    console.log(document.location.origin);
    if (sessionStorage.getItem('authToken') == '' || sessionStorage.getItem('authToken') == null) {
        localStorage.clear();
        sessionStorage.clear();
        rimuoviNavbarEsistente();

        //console.log(errore);
        alert("Effettuare il login per accedere al sistema");
        const elementoModale = document.getElementById('modaleLogIn');
        const mioModale = bootstrap.Modal.getOrCreateInstance(elementoModale);
        mioModale.show();
    }
    //gestisciToken();
}

function verificaUtente() {
    let username = $("#input-User").val();
    let password = $("#input-Password").val();

    if (username.trim() == "" || password.trim() == "") {
        alert("Attenzione: Utente e password obbligatori");
        if (password.trim() == "") {
            $("#input-Password").focus();
        }
        else {
            $("#input-User").focus();
        }
        return;
    }

    //console.log(`Utente: ${username} e password: ${password}`);

    let auth = {
        username,
        password
    };

    //console.log("Dati alla routine" + JSON.stringify(auth));

    $.ajax({

        url: "http://localhost:5047/Auth/login",
        type: "POST",
        data: JSON.stringify(auth),
        contentType: "application/json",
        headers: {
            "X-Tunnel-Skip-AntiPhishing-Page": "true",
            "Access-Control-Allow-Origin": document.location.origin
        },
        success: function (risultato) {
            sessionStorage.clear();
            console.log(risultato.token);

            var token = risultato['token'];
            var tipoUtente = risultato['tipoUtente'];

            sessionStorage.setItem('authToken', token);
            sessionStorage.setItem('tipoUtente', tipoUtente);

            dismissModal();

            rimuoviNavbarEsistente();
            renderNavbar();

            alert("Login effettuato con successo!");

        },
        error: function (errore) {
            sessionStorage.clear();
            sessionStorage.clear();
            console.log(errore);
            rimuoviNavbarEsistente();
            renderNavbar();
            alert("Utente non consentito!");
        }
    })

    gestisciToken();
}

function gestisciToken() {

    console.log("Sono entrato nella funzione gestisciToken");

    // 1. Leggere il token grezzo dal Local Storage

    const token = sessionStorage.getItem('authToken');
    const tipoUtente = sessionStorage.getItem('tipoUtente');
    console.log('Gestisci token ' + token)

    // 2. Decodificare il token (se è un JWT) per leggerne il contenuto
    if (token) {

        const base64Url = token.toString().split('.')[1];

        const base64 = base64Url.toString().replace(/-/g, '+').replace(/_/g, '/');

        const jsonPayload = decodeURIComponent(atob(base64).split('').map(function (c) {
            return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(''));

        const payloadData = JSON.parse(jsonPayload);

        console.log('Dati utente nel token:', payloadData);

        //$("#modaleLogIn").modal("hide");
    }
}

function dismissModal() {
    const elementoModale = document.getElementById('modaleLogIn');
    const mioModale = bootstrap.Modal.getOrCreateInstance(elementoModale);
    mioModale.hide();
}

LogIn();