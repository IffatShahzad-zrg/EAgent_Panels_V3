const AUDIO_KEY = "audioEnabled";

function isAudioEnabled() {
    return localStorage.getItem(AUDIO_KEY) !== "false";
}

function updateAudioIcon() {
    const btn = document.getElementById("btnAudioToggle");
    if (btn) {
        btn.innerText = isAudioEnabled() ? "🔊" : "🔇";
    }
}

function toggleAudio() {
    localStorage.setItem(AUDIO_KEY, isAudioEnabled() ? "false" : "true");
    updateAudioIcon();
}

function playAudio(audioId) {
    if (!isAudioEnabled || !isAudioEnabled()) return;

    var audio = document.getElementById(audioId);
    if (audio) {
        audio.currentTime = 0;
        audio.volume = 0.5;
        audio.play().catch(() => { });
    }
}

document.addEventListener("DOMContentLoaded", function () {
    if (localStorage.getItem(AUDIO_KEY) === null) {
        localStorage.setItem(AUDIO_KEY, "true");
    }
    updateAudioIcon();

    var btn = document.getElementById("btnAudioToggle");
    if (btn) btn.addEventListener("click", toggleAudio);
});
