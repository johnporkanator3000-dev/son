// Drives the KNI/XNA game loop from the browser's animation frame.
window.initRenderJS = (instance) => {
  window.theInstance = instance;
  window.requestAnimationFrame(window.renderJS);
};
window.renderJS = () => {
  window.requestAnimationFrame(window.renderJS);
  window.theInstance.invokeMethod('TickDotNet');
};
