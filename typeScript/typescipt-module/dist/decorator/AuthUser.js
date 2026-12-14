var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
function log(target, propertyKey, descriptor) {
    console.log("MethodName:", propertyKey);
    let originalMethod = descriptor.value;
    //   console.log(originalMethod);
    descriptor.value = function (...a) {
        console.log("method started");
        // let res = originalMethod(this, a);
        // console.log(this);
        if (a[0] == "akbar@gmail.com" && a[1] == "ak@1234") {
            originalMethod.apply(this, a);
        }
        else {
            console.log("Failed to login");
        }
        console.log("method completed");
        // return res;
    };
}
export class Employee {
    // method decorator
    login(username, password) {
        console.log("emp logged in successfully");
    }
}
__decorate([
    log
], Employee.prototype, "login", null);
// let arr=[]
//# sourceMappingURL=AuthUser.js.map