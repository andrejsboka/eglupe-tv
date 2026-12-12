'use strict';
const tiles = [...document.querySelectorAll('.tile')];
const jellyfin = document.getElementById('jellyfin');
const status = document.getElementById('status');
const url = window.EGLUPE_TV?.jellyfin;
if (url) {
  jellyfin.href = url;
  jellyfin.removeAttribute('aria-disabled');
}
jellyfin.addEventListener('click', event => {
  if (!url) {
    event.preventDefault();
    status.textContent = 'Jellyfin is not configured. Ask your helper to set its address.';
  }
});
tiles[0].focus();
document.addEventListener('keydown', event => {
  if (!['ArrowRight','ArrowLeft','ArrowUp','ArrowDown'].includes(event.key)) return;
  event.preventDefault();
  const current = tiles.indexOf(document.activeElement);
  const step = ['ArrowRight','ArrowDown'].includes(event.key) ? 1 : -1;
  const index = current === -1 ? 0 : (current + step + tiles.length) % tiles.length;
  tiles[index].focus();
});
