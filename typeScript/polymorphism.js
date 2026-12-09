"use strict";
class Amazon {
    order() {
        console.log("user orders");
    }
}
class Colths extends Amazon {
    order() {
        console.log("user orders cloths");
    }
}
class GroceryItems extends Amazon {
    order() {
        console.log("user orders GroceryItems");
    }
}
class Footwear extends Amazon {
    order() {
        console.log("user orders Footwwear");
    }
}
class User {
    static buy(a1) {
        a1.order();
    }
}
// let f1=new Footwear();
User.buy(new Footwear());
