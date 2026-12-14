var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
function Role(role) {
    return function (target) {
        console.log("class :", target);
        console.log("Required :", role);
    };
}
let AdminDashBoard = class AdminDashBoard {
    display() {
        console.log("welcome to Admin DashBorad");
    }
};
AdminDashBoard = __decorate([
    Role("admin")
], AdminDashBoard);
export { AdminDashBoard };
let UserDashBoard = class UserDashBoard {
    display() {
        console.log("Welcome to User DashBoard");
    }
};
UserDashBoard = __decorate([
    Role("user")
], UserDashBoard);
export { UserDashBoard };
//# sourceMappingURL=RoleBaseAccess.js.map