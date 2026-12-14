// import { User } from "./decorator/Login.js";
// let u1 = new User();
// u1.login();
// let student:any={};
// Object.defineProperty(student,"name",{value:"akbar",enumerable=true})
import { AdminDashBoard, UserDashBoard } from "./decorator/RoleBaseAccess.js";
// let r1 = new AdminDashBoard();
// r1.display();
// let r2 = new UserDashBoard();
// r2.display();
new AdminDashBoard().display();
new UserDashBoard().display();
//# sourceMappingURL=app.js.map