// PICO Spatial SDK - WebSpatial integration for PICO OS
const picoSpatial = window.WebSpatial ? new window.WebSpatial() : null;
if (picoSpatial) {
  picoSpatial.enableSpatial();
  console.log("PICO Spatial SDK enabled for Sanaa Al Khamsin VR");
}
// WebSpatial / WebXR spatial features for PICO headsets
// Enables immersive-vr sessions, local-floor tracking and controllers
async function checkSpatialSupport() {
  if (!navigator.xr) return false;
  return await navigator.xr.isSessionSupported("immersive-vr");
}

function addSpatialControllers(scene) {
  ["left", "right"].forEach(function (hand) {
    const controller = document.createElement("a-entity");
    controller.setAttribute("laser-controls", "hand: " + hand);
    controller.setAttribute("raycaster", "objects: .clickable");
    scene.appendChild(controller);
  });
}

function enableSpatialTracking(scene) {
  scene.setAttribute("webxr", "referenceSpaceType: local-floor");
  scene.setAttribute("vr-mode-ui", "enabled: true");
}
