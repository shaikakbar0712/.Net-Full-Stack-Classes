// import { callUsers } from "./model/Users.js";
// import { Product } from "./model/Products.js";
// import { Order } from "./model/Orders.js";
// let user = callUsers({
//   name: "akbar",
//   age: 21,
//   phoneNo: 1234321123,
//   email: "akbar@gmail.com",
//   address: "Gudivada",
// });
// console.log(user);
// class Display extends Product {
//   static callProductProperties() {
//     let p1 = new Product({ name: "laptop", brand: "Lenovo", price: 56700 });
//     console.log(p1.getProducts());
//     p1.productDetails.name = "mobile";
//     p1.productDetails.brand = "Apple";
//     console.log("updated Product:", p1.getProducts());
//   }
// }
// class DisplayOrders extends Order {
//   static callOrderDetails() {
//     let o1 = new Order({
//       productName: "Electronics",
//       orderStatus: "Shipped",
//       orderDetails: "Mobile Phone",
//       orderId: 1,
//       userId: 21,
//       deliveryAddress: "gudivada",
//     });
//     console.log(o1.getOrder());
//   }
// }
// Display.callProductProperties();
// DisplayOrders.callOrderDetails();
// import { Subject } from "./decorator/Subject.js";
// new Subject("JAVA")
// // console.log("SubjectName:",s1.name);
// import { College } from './decorator/College.js';
// new College("JNTUK");
// // console.log("universityName:",c1.name);
import { Employee } from "./decorator/AuthUser.js";
let emp1 = new Employee();
emp1.login("akbar@gmail.com", "ak@1234");
emp1.login("userak@gmail.com", "user@1234");
//# sourceMappingURL=main.js.map