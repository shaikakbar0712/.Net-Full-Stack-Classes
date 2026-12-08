"use strict";
class MainClass {
    AtmPin = null;
    constructor(AtmPin) {
        this.AtmPin = AtmPin;
    }
    static test(name, age) {
        console.log(name);
        console.log(age);
    }
}
MainClass.test("akbar", 22);
let a1 = new MainClass(7895);
console.log(a1.AtmPin);
