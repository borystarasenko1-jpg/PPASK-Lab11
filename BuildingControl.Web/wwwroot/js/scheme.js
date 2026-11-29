// Періодичне оновлення показань на мнемосхемі без перезавантаження сторінки
function formatValue(value, unit) {
    if (typeof value === 'boolean') {
        return value ? 'рух є' : 'руху немає';
    }
    if (typeof value === 'number') {
        return value.toFixed(1) + ' ' + unit;
    }
    return String(value) + ' ' + unit;
}

function showReading(r) {
    const box = document.querySelector(`.sensor[data-topic="${r.topic}"]`);
    if (!box) {
        return;
    }
    const unit = box.dataset.unit || '';
    box.querySelector('.value').textContent = formatValue(r.value, unit);
    box.classList.toggle('alarm', r.value > Number(box.dataset.max));
    box.title = 'Виміряно: ' + new Date(r.measuredAtUtc).toLocaleString('uk-UA');
    box.classList.add('fresh');
    setTimeout(() => box.classList.remove('fresh'), 600);
}

async function refresh() {
    const status = document.getElementById('scheme-status');
    try {
        const res = await fetch('/Scheme/Current', { cache: 'no-store' });
        if (res.redirected) {
            window.location.reload();
            return;
        }
        const list = await res.json();
        list.forEach(showReading);
        status.textContent = list.length === 0
            ? 'Сервер ще не отримав жодного повідомлення MQTT'
            : 'Останнє оновлення: ' + new Date().toLocaleTimeString('uk-UA') + ' (датчиків: ' + list.length + ')';
    } catch (e) {
        status.textContent = 'Помилка зв\'язку з сервером';
    }
}

refresh();
setInterval(refresh, 2000);
