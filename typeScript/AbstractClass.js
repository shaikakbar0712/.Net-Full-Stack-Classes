"use strict";
class Prooduct {
    name;
    brand;
    price;
    constructor(name, brand, price) {
        this.name = name;
        this.brand = brand;
        this.price = price;
    }
    applyDiscount(percentage) {
        return this.price - this.price / percentage;
    }
}
class Ecommerce extends Prooduct {
    getProductDetails() {
        return [this.name, this.brand, this.price];
    }
}
let p1 = new Ecommerce("iphone", "Apple", 200000);
console.log(p1.getProductDetails());
console.log("Actual Price:", p1.price);
console.log("Discounted Price:", p1.applyDiscount(15));
