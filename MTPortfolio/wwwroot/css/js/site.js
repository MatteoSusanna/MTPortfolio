//LOADER
function showLoader() {
    let loader = document.createElement('div');
    loader.id = 'loader';
    loader.style.position = 'fixed';
    loader.style.top = '0';
    loader.style.left = '0';
    loader.style.width = '100%';
    loader.style.height = '100%';
    loader.style.backgroundColor = 'rgba(0, 0, 0, 0.5)';
    loader.style.display = 'flex';
    loader.style.justifyContent = 'center';
    loader.style.alignItems = 'center';
    loader.style.zIndex = '9999';

    let spinner = document.createElement('div');
    spinner.className = 'spinner-border text-light';
    spinner.role = 'status';
    loader.appendChild(spinner);

    document.body.appendChild(loader);
}

function hideLoader() {
    let loader = document.getElementById('loader');
    if (loader) {
        document.body.removeChild(loader);
    }
}

//Alert error, success, warning
function PrintMessage(message, alertType = 'success', timeout = 3000) {
    // Crea l'elemento div per l'alert
    var alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${alertType} alert-dismissible fade show alert-banner`;
    alertDiv.role = 'alert';

    // Aggiungi il contenuto del messaggio
    alertDiv.innerHTML = `
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        `;

    // Aggiungi il banner al body
    document.body.appendChild(alertDiv);

    // Rimuovi il banner dopo il timeout
    setTimeout(() => {
        alertDiv.classList.remove('show');
        alertDiv.classList.add('fade');
        setTimeout(() => alertDiv.remove(), 150); // Rimuovi dopo la transizione
    }, timeout);
}



//Scroll top
function scrollToTop() {
    window.scrollTo({
        top: 0,
        behavior: 'smooth' // Effetto scorrimento liscio
    });
}