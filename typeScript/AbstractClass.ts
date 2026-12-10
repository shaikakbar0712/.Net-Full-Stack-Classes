abstract class Prooduct{
    name:string;
    brand:string;
    price:number;
    constructor(name:string,brand:string,price:number){
            this.name=name;
            this.brand=brand;
            this.price=price;
        }
        abstract getProductDetails():any[];

        applyDiscount(percentage:number):number{
            return this.price - this.price/percentage;
        }
}
class Ecommerce extends Prooduct{
    getProductDetails(): any[] {
        return [this.name,this.brand,this.price]
    }
}

let p1=new Ecommerce("iphone","Apple",200000)
console.log(p1.getProductDetails());
console.log("Actual Price:",p1.price);

console.log("Discounted Price:",p1.applyDiscount(15));


