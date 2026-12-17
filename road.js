// Al Khamsin Street road with white lane markings
function createRoad() {
  const road = document.createElement("a-plane");
  road.setAttribute("rotation", "-90 0 0");
  road.setAttribute("width", "14");
  road.setAttribute("height", "120");
  road.setAttribute("color", "#333333");
  return road;
}

function createLaneMarking(x, z) {
  const marking = document.createElement("a-plane");
  marking.setAttribute("rotation", "-90 0 0");
  marking.setAttribute("position", x + " 0.01 " + z);
  marking.setAttribute("width", "0.25");
  marking.setAttribute("height", "3");
  marking.setAttribute("color", "#ffffff");
  return marking;
}
