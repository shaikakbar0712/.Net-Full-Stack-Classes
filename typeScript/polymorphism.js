"use strict";
// class Amazon{
// order():void{
//     console.log("user orders");  
// }
// }
// class Colths extends Amazon{
// order():void{
//     console.log("user orders cloths");  
// }
// }
// class GroceryItems extends Amazon{
// order():void{
//     console.log("user orders GroceryItems");  
// }
// }
// class Footwear extends Amazon{
// order():void{
//     console.log("user orders Footwwear");  
// }
// }
// class User{
//     static buy(a1:Amazon){
//         a1.order()
//     }
// }
// // let f1=new Footwear();
// User.buy(new Footwear())
// User.buy(new Colths());
// User.buy(new GroceryItems())
class SendMessage {
    send(text, phoneNo) {
        console.log("Text:", text);
        console.log("PHoneNO:", phoneNo);
    }
}
let m1 = new SendMessage();
m1.send("hi");
m1.send("Hello");
m1.send(243256335464);
