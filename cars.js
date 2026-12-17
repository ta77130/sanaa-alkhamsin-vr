// Car colors used in the Al Khamsin Street scene
const carColors = ["#d32f2f", "#ffffff", "#d32f2f", "#ffffff"];

function createCar(color, x, z) {
  const car = document.createElement("a-box");
  car.setAttribute("position", x + " 0.5 " + z);
  car.setAttribute("width", "1.8");
  car.setAttribute("height", "0.7");
  car.setAttribute("depth", "4");
  car.setAttribute("color", color);
  return car;
}
