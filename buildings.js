// Buildings on both sides of Al Khamsin Street
const buildingColors = ["#c9a87c", "#b08968", "#d6ccc2", "#a98467"];

function createBuilding(color, x, z, height) {
  const building = document.createElement("a-box");
  building.setAttribute("position", x + " " + height / 2 + " " + z);
  building.setAttribute("width", "8");
  building.setAttribute("height", height);
  building.setAttribute("depth", "8");
  building.setAttribute("color", color);
  return building;
}
