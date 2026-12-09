/* ============================================
   Song.js - Carousel + audio player + reveals
   SquareSpace "Lexington" Fluid replica
   Dilan Real - PoliMusic V3
   ============================================ */

(function () {
    'use strict';

    var currentAudio = null;
    var currentButton = null;

    /* ---------- Time formatter ---------- */
    function formatTime(seconds) {
        if (isNaN(seconds)) return '0:00';
        var min = Math.floor(seconds / 60);
        var sec = Math.floor(seconds % 60);
        return min + ':' + (sec < 10 ? '0' + sec : sec);
    }

    function playIcon() {
        return '<svg viewBox="0 0 24 24"><path d="M8 5v14l11-7z"/></svg>';
    }

    function pauseIcon() {
        return '<svg viewBox="0 0 24 24"><path d="M6 4h4v16H6zM14 4h4v16h-4z"/></svg>';
    }

    /* ---------- Reset every progress bar ---------- */
    function resetBars() {
        var fills = document.querySelectorAll(
            '.song-inline-player-fill, .song-card-fill'
        );
        for (var i = 0; i < fills.length; i++) {
            fills[i].style.width = '0%';
        }

        var times = document.querySelectorAll(
            '.song-inline-player-time, .song-card-time'
        );
        for (var j = 0; j < times.length; j++) {
            times[j].textContent = '0:00';
        }
    }

    /* ---------- Pause current track ---------- */
    function pauseCurrent() {
        if (currentAudio) {
            currentAudio.pause();
            currentAudio.currentTime = 0;
            currentAudio = null;
        }
        if (currentButton) {
            currentButton.classList.remove('playing');
            currentButton.innerHTML = playIcon();
            currentButton = null;
        }
        resetBars();
    }

    /* ---------- Toggle playback ---------- */
    function togglePlay(button, audioUrl, songId) {
        if (currentButton === button) {
            pauseCurrent();
            return;
        }

        pauseCurrent();

        currentAudio = new Audio(audioUrl);
        currentButton = button;

        currentAudio.play().then(function () {
            button.classList.add('playing');
            button.innerHTML = pauseIcon();
        }).catch(function (err) {
            if (err && err.name !== 'AbortError') {
                console.log('Playback error:', err);
            }
        });

        /* Locate the progress UI that belongs to this button */
        var row = button.closest('.song-inline-player');
        var playerBar = button.closest('.song-card-player');
        var fill = null;
        var timeDisplay = null;
        var track = null;

        if (row) {
            fill = row.querySelector('.song-inline-player-fill');
            timeDisplay = row.querySelector('.song-inline-player-time');
            track = row.querySelector('.song-inline-player-track');
        } else if (playerBar) {
            fill = playerBar.querySelector('.song-card-fill');
            timeDisplay = playerBar.querySelector('.song-card-time');
            track = playerBar.querySelector('.song-card-track');
        }

        currentAudio.addEventListener('timeupdate', function () {
            if (currentAudio && currentAudio.duration) {
                var pct = (currentAudio.currentTime / currentAudio.duration) * 100;
                if (fill) fill.style.width = pct + '%';
                if (timeDisplay) {
                    timeDisplay.textContent =
                        formatTime(currentAudio.currentTime) + ' / ' + formatTime(currentAudio.duration);
                }
            }
        });

        currentAudio.addEventListener('ended', pauseCurrent);

        /* Seek by clicking the track */
        if (track) {
            track.onclick = function (e) {
                if (!currentAudio || !currentAudio.duration) return;
                var rect = track.getBoundingClientRect();
                var pct = (e.clientX - rect.left) / rect.width;
                if (pct < 0) pct = 0;
                if (pct > 1) pct = 1;
                currentAudio.currentTime = pct * currentAudio.duration;
            };
        }

        incrementPlays(songId);
    }

    /* ---------- Increment plays via handler ---------- */
    function incrementPlays(songId) {
        var xhr = new XMLHttpRequest();
        xhr.open('GET', 'SongPlayHandler.ashx?id=' + songId, true);
        xhr.onreadystatechange = function () {
            if (xhr.readyState === 4 && xhr.status === 200) {
                try {
                    var resp = JSON.parse(xhr.responseText);
                    if (resp.plays === undefined) return;

                    var tableEl = document.getElementById('plays-' + songId);
                    if (tableEl) {
                        tableEl.textContent = resp.plays + ' reproducciones';
                    }

                    var gridEl = document.getElementById('plays-grid-' + songId);
                    if (gridEl) {
                        gridEl.textContent = resp.plays + ' reproducciones';
                    }
                } catch (e) {
                    /* ignore parse errors */
                }
            }
        };
        xhr.send();
    }

    /* ---------- Wire up all play buttons ---------- */
    function initPlayButtons() {
        var buttons = document.querySelectorAll(
            '.song-inline-player-btn, .song-card-play, .song-card-player-btn'
        );

        for (var i = 0; i < buttons.length; i++) {
            (function (btn) {
                var url = btn.getAttribute('data-audio-url');
                var id = btn.getAttribute('data-song-id');
                if (!url || !id) return;

                btn.addEventListener('click', function (e) {
                    e.preventDefault();
                    togglePlay(btn, url, id);
                });
            })(buttons[i]);
        }
    }

    /* ---------- Carousel arrows ---------- */
    function initCarousel() {
        var track = document.getElementById('songTrack');
        var prev = document.getElementById('songPrev');
        var next = document.getElementById('songNext');
        if (!track || !prev || !next) return;

        function step() {
            var card = track.querySelector('.song-card');
            if (!card) return 320;
            var gap = parseFloat(getComputedStyle(track).columnGap || '26') || 26;
            return card.getBoundingClientRect().width + gap;
        }

        function updateArrows() {
            var maxScroll = track.scrollWidth - track.clientWidth;
            prev.disabled = track.scrollLeft <= 4;
            next.disabled = track.scrollLeft >= maxScroll - 4;
        }

        prev.addEventListener('click', function () {
            track.scrollBy({ left: -step(), behavior: 'smooth' });
        });

        next.addEventListener('click', function () {
            track.scrollBy({ left: step(), behavior: 'smooth' });
        });

        track.addEventListener('scroll', function () {
            window.requestAnimationFrame(updateArrows);
        });

        window.addEventListener('resize', updateArrows);
        updateArrows();
    }

    /* ---------- Grid / Table toggle ---------- */
    function initViewToggle() {
        var buttons = document.querySelectorAll('.song-view-toggle button');
        var grid = document.getElementById('gridView');
        var table = document.getElementById('tableView');
        if (!buttons.length || !grid || !table) return;

        for (var i = 0; i < buttons.length; i++) {
            (function (btn) {
                btn.addEventListener('click', function () {
                    for (var j = 0; j < buttons.length; j++) {
                        buttons[j].classList.remove('active');
                    }
                    btn.classList.add('active');

                    var view = btn.getAttribute('data-view');
                    if (view === 'grid') {
                        grid.classList.remove('song-hidden');
                        table.classList.add('song-hidden');
                    } else {
                        grid.classList.add('song-hidden');
                        table.classList.remove('song-hidden');
                    }
                });
            })(buttons[i]);
        }
    }

    /* ---------- Scroll reveal for cards ---------- */
    function initScrollReveal() {
        var cards = document.querySelectorAll('.song-card');
        if (!cards.length) return;

        if (!('IntersectionObserver' in window)) {
            for (var k = 0; k < cards.length; k++) {
                cards[k].classList.add('reveal');
            }
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            for (var i = 0; i < entries.length; i++) {
                if (!entries[i].isIntersecting) continue;

                var card = entries[i].target;
                var siblings = card.parentNode.children;
                var index = Array.prototype.indexOf.call(siblings, card);
                var delay = Math.max(index, 0) * 90;

                window.setTimeout(function (c) {
                    c.classList.add('reveal');
                }, delay, card);

                observer.unobserve(card);
            }
        }, { threshold: 0.12, rootMargin: '0px 0px -50px 0px' });

        for (var j = 0; j < cards.length; j++) {
            observer.observe(cards[j]);
        }
    }

    /* ---------- Init ---------- */
    function init() {
        initPlayButtons();
        initCarousel();
        initViewToggle();
        initScrollReveal();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
