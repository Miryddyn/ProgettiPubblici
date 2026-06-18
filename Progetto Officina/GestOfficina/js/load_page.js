function renderNavbar() {
    // 1. Recupera il profilo dal sessionStorage
    const authData = sessionStorage.getItem('tipoUtente');
    //console.log(authData);
    
    // Gestione del profilo (stringa semplice o estrazione da oggetto JSON)
    let profilo = null;
    if (authData) {
        try {
            const parsed = JSON.parse(authData);
            profilo = parsed.ruolo || parsed; 
        } catch (e) {
            profilo = authData;
        }
    }

    // Lista dei profili validi accettati dal sistema
    const profiliValidi = ['ADMIN', 'USER', 'CUSTOMER'];
    const esitoProfilo = profiliValidi.includes(profilo) ? profilo : 'Nessuno';

    // Se l'utente è totalmente 'null' e non vuoi proprio mostrare la barra, scommenta qui:
    // if (!authData) { rimuoviNavbarEsistente(); return; }

     // 2. Definizione delle voci di menu con i relativi permessi
    const tutteLeVoci = [
        { id: 1, testo: 'Lista Clienti', link: 'lista_clienti.html', permessi: ['ADMIN', 'USER'] },
        { id: 2, testo: 'Lista Interventi', link: 'lista_interventi.html', permessi: ['ADMIN', 'CUSTOMER'] },
        { id: 3, testo: 'Inserisci Cliente', link: 'ins_cliente.html', permessi: ['ADMIN', 'USER'] },
        { id: 4, testo: 'Inserisci Intervento', link: 'ins_intervento.html', permessi: ['ADMIN', 'USER'] }
    ];

    //console.log(' tutte le voci ' + tutteLeVoci);
    // Filtra i link in base al profilo corrente
    const vociAbilitate = tutteLeVoci.filter(voce => voce.permessi.includes(esitoProfilo));
    //console.log(vociAbilitate);
    // 3. Pulisce la vecchia navbar prima di rimpiazzarla
    rimuoviNavbarEsistente();

    // 4. Creazione della struttura base Bootstrap
    const nav = document.createElement('nav');
    nav.id = 'navbarNav';
    nav.className = 'navbar navbar-expand-lg navbar-dark bg-dark';

    const container = document.createElement('div');
    container.className = 'container-fluid';
    container.innerHTML = `<a class="navbar-brand" href="index.html">GestOff</a>`;

    // Pulsante Toggler per Mobile
   const toggler = document.createElement('button');
    toggler.className = 'navbar-toggler';
    toggler.setAttribute('data-bs-toggle', 'collapse');
    toggler.setAttribute('data-bs-target', '#navbarNav');
    toggler.setAttribute('aria-controls','navbarNav'); 
    toggler.setAttribute('aria-expanded','false'); 
    toggler.setAttribute('aria-label','Toggle navigation');
    toggler.innerHTML = '<span class="navbar-toggler-icon"></span>';
    container.appendChild(toggler);

    // Contenitore ad apertura (Collapse)
    const collapseDiv = document.createElement('div');
    collapseDiv.className = 'collapse navbar-collapse';
    collapseDiv.id = 'navbarNav';

    // Lista dei Link a sinistra
    const ul = document.createElement('ul');
    ul.className = 'navbar-nav me-auto';

    vociAbilitate.forEach(voce => {
        const li = document.createElement('li');
        li.className = 'nav-item';
        
        let linkFinale = voce.link;
        // Specifica per il cliente sul link degli interventi
        if (esitoProfilo === 'CUSTOMER' && voce.id === 2) {
             linkFinale = 'lista_interventi.html?FiltroSoliMieiInterventi=true'; 
       }

        li.innerHTML = `<a class="nav-link" href="${linkFinale}">${voce.testo}</a>`;
        ul.appendChild(li);
    });
    collapseDiv.appendChild(ul);

    // 5. Gestione dinamica dei pulsanti di Azione a destra (Login / Logout)
    const areaAzioni = document.createElement('div');
    areaAzioni.className = 'd-flex align-items-center gap-3';

    if (esitoProfilo == 'Nessuno') {
        // Mostra SOLO il bottone di Login
        const btnLogin = document.createElement('a');

        btnLogin.className = 'btn btn-outline-light btn-sm';
        btnLogin.innerText = 'Accedi';
        const badge = document.getElementById('messaggioTipoUtente')
        if (badge){
            badge.remove();            
        }
        areaAzioni.appendChild(btnLogin);
        btnLogin.addEventListener('click', () => {
            LogIn();
            rimuoviNavbarEsistente();
           //window.location.href = 'index_copy.html'; // Reindirizza l'utente
        })
    } else {
        // Mostra il badge del ruolo attivo
        const badge = document.createElement('span');
        badge.id='messaggioTipoUtente';
        badge.className = 'navbar-text badge bg-secondary px-3 py-2 text-white';
        badge.innerText = 'Tipo Utente: ' + esitoProfilo;
        areaAzioni.appendChild(badge);

        // Mostra il bottone di Logout
        const btnLogout = document.createElement('button');
        btnLogout.className = 'btn btn-danger btn-sm';
        btnLogout.innerText = 'Esci';
        
        // Al click cancella l'authToken dal sessionStorage e ridisegna la navbar al volo
        btnLogout.addEventListener('click', () => {
            sessionStorage.clear();
            rimuoviNavbarEsistente();
            if(window.location.href!='index.html'){
                window.location.href = 'index.html'; // Reindirizza l'utente
            }
        });
        
        areaAzioni.appendChild(btnLogout);

        
    }

    collapseDiv.appendChild(areaAzioni);
    container.appendChild(collapseDiv);
    
    nav.appendChild(container);
    
    // Inserisce la barra in cima al documento
    document.body.prepend(nav);
}

// Funzione di pulizia DOM
function rimuoviNavbarEsistente() {
    const vecchiaNav = document.getElementById('navbarNav');
    
    if (vecchiaNav) {
        //console.log(vecchiaNav.innerHTML);
        vecchiaNav.remove();
    }
}

// Esecuzione immediata al caricamento del documento
document.addEventListener('DOMContentLoaded', renderNavbar);
