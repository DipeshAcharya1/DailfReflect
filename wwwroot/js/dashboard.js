let moodChart, tagChart, wordChart;

function renderMoodChart(data) {
    const ctx = document.getElementById('moodChart');

    if (moodChart) moodChart.destroy();

    moodChart = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: Object.keys(data),
            datasets: [{
                data: Object.values(data)
            }]
        }
    });
}

function renderTagChart(data) {
    const ctx = document.getElementById('tagChart');

    if (tagChart) tagChart.destroy();

    tagChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: Object.keys(data),
            datasets: [{
                data: Object.values(data)
            }]
        }
    });
}

function renderWordChart(labels, values) {
    const ctx = document.getElementById('wordChart');

    if (wordChart) wordChart.destroy();

    wordChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                data: values,
                fill: false
            }]
        }
    });
}
