function Role(role: string) {
  return function (target: Function) {
    console.log("class :", target);
    console.log("Required :",role);
  };
}
@Role("admin")
export class AdminDashBoard {
  display() {
    console.log("welcome to Admin DashBorad");
  }
}
@Role("user")
export class UserDashBoard {
  display() {
    console.log("Welcome to User DashBoard");
  }
}
