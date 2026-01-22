const API_URL = '/api';

async function fetchEmployees() {
    const response = await fetch(`${API_URL}/employees`);
    const data = await response.json();
    const tbody = document.querySelector('#employeesTable tbody');
    if (!tbody) return;
    tbody.innerHTML = '';
    data.forEach(emp => {
        tbody.innerHTML += `
            <tr>
                <td>${emp.matricule}</td>
                <td>${emp.nom} ${emp.prenom}</td>
                <td>${emp.fonction}</td>
                <td>${emp.base}</td>
            </tr>`;
    });
}

async function addEmployee(event) {
    event.preventDefault();
    const formData = new FormData(event.target);
    const employee = Object.fromEntries(formData.entries());

    await fetch(`${API_URL}/employees`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(employee)
    });

    alert('Employee added!');
    if (document.querySelector('#employeesTable')) fetchEmployees();
    event.target.reset();
}

async function fetchCalculations() {
    const response = await fetch(`${API_URL}/calculations`);
    const data = await response.json();
    const tbody = document.querySelector('#calculationsTable tbody');
    if (!tbody) return;
    tbody.innerHTML = '';
    data.forEach(calc => {
        tbody.innerHTML += `
            <tr>
                <td>${calc.employeeMatricule}</td>
                <td>${calc.mois}/${calc.annee}</td>
                <td>${calc.montantDevise} EUR</td>
                <td>${calc.tauxChangeApplique}</td>
                <td>${calc.deficitDeduit}</td>
                <td>${calc.montantFinalTND} TND</td>
            </tr>`;
    });
}

async function performCalculation(event) {
    event.preventDefault();
    const formData = new FormData(event.target);
    const request = Object.fromEntries(formData.entries());
    // Convert types
    request.mois = parseInt(request.mois);
    request.annee = parseInt(request.annee);
    request.inputAmount = parseFloat(request.inputAmount);

    const response = await fetch(`${API_URL}/calculations`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(request)
    });

    if (response.ok) {
        alert('Calculation successful!');
        fetchCalculations();
    } else {
        const error = await response.json();
        alert('Error: ' + error.message);
    }
}

// Data Entry Helpers
async function addRate(event) {
    event.preventDefault();
    const formData = new FormData(event.target);
    const data = Object.fromEntries(formData.entries());
    data.mois = parseInt(data.mois);
    data.annee = parseInt(data.annee);
    data.valeur = parseFloat(data.valeur);

    await fetch(`${API_URL}/rates`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    alert('Rate added!');
    event.target.reset();
}

async function addDeficit(event) {
    event.preventDefault();
    const formData = new FormData(event.target);
    const data = Object.fromEntries(formData.entries());
    data.montant = parseFloat(data.montant);
    // Date handling if needed

    await fetch(`${API_URL}/deficits`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    alert('Deficit added!');
    event.target.reset();
}
