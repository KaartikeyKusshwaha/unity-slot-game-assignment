
(function () {
  function fitGame() {
    const canvas = document.getElementById('unity-canvas');
    const ratio = Math.min(window.devicePixelRatio || 1, 2);
    canvas.style.width = window.innerWidth + 'px';
    canvas.style.height = window.innerHeight + 'px';
    canvas.width = Math.round(window.innerWidth * ratio);
    canvas.height = Math.round(window.innerHeight * ratio);
  }
  window.addEventListener('resize', fitGame);
  document.addEventListener('fullscreenchange', fitGame);
  fitGame();
})();
