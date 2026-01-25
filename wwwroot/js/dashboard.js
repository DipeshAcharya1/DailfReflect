window.moodChart = null;
window.tagChart = null;
window.wordChart = null;

function renderMoodChart(data) {
    const ctx = document.getElementById('moodChart');
    if (!ctx) return console.warn("Mood chart element not found!");

    if (window.moodChart) window.moodChart.destroy();

    window.moodChart = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: Object.keys(data),
            datasets: [{
                data: Object.values(data),
                backgroundColor: ['#4caf50','#ffeb3b','#f44336'] // Positive, Neutral, Negative colors
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { position: 'bottom' }
            }
        }
    });
}

function renderTagChart(data) {
    const ctx = document.getElementById('tagChart');
    if (!ctx) return console.warn("Tag chart element not found!");

    if (window.tagChart) window.tagChart.destroy();

    window.tagChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: Object.keys(data),
            datasets: [{
                label: 'Tag Count',
                data: Object.values(data),
                backgroundColor: '#2196f3'
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { display: false } },
            scales: { y: { beginAtZero: true } }
        }
    });
}

function renderWordChart(labels, values) {
    const ctx = document.getElementById('wordChart');
    if (!ctx) return console.warn("Word chart element not found!");

    if (window.wordChart) window.wordChart.destroy();

    window.wordChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'Word Count',
                data: values,
                borderColor: '#ff9800',
                backgroundColor: 'rgba(255,152,0,0.2)',
                fill: true,
                tension: 0.3
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { position: 'top' } },
            scales: { y: { beginAtZero: true } }
        }
    });
}
