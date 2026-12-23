// WebSpatial initialization for PICO
if (window.WebSpatial) {
  const pico = new window.WebSpatial();
  pico.enableSpatial();
  console.log("WebSpatial enabled");
}

// Check if the device supports WebXR spatial features
async function checkSpatialSupport() {
  if (!navigator.xr) return false;
  try {
    return await navigator.xr.isSessionSupported("immersive-vr");
  } catch (e) {
    return false;
  }
}

// Add spatial controllers to the A-Frame scene
function addSpatialControllers(scene) {
  const left = document.createElement("a-entity");
  left.setAttribute("laser-controls", "hand: left");
  left.setAttribute("raycaster", "objects: .clickable");
  const right = document.createElement("a-entity");
  right.setAttribute("laser-controls", "hand: right");
  right.setAttribute("raycaster", "objects: .clickable");
  scene.appendChild(left);
  scene.appendChild(right);
}

// Enable 6DOF tracking on the scene
function enableSpatialTracking(scene) {
  scene.setAttribute("webxr", "optionalFeatures: local-floor, bounded-floor, hand-tracking");
  return true;
}

// Invoke helpers - fix for PICO check
document.addEventListener("DOMContentLoaded", async function() {
  const scene = document.querySelector("a-scene");
  if (!scene) return;
  const supported = await checkSpatialSupport();
  if (supported) {
    addSpatialControllers(scene);
    enableSpatialTracking(scene);
    console.log("PICO Spatial helpers invoked");
  }
});
