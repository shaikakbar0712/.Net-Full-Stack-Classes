var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { LogClass } from "../decorators/LogClass.js";
import { Required, validateRequiredProperties } from "../decorators/Required.js";
let Employee = class Employee {
    constructor(data) {
        this.id = data.id;
        this.name = data.name;
        this.email = data.email;
        this.salary = data.salary;
        this.isFullTime = data.isFullTime;
        this.skills = data.skills;
        this.status = data.status;
        if (data.departmentName !== undefined) {
            this.departmentName = data.departmentName;
        }
        if (data.address !== undefined) {
            this.address = data.address;
        }
        validateRequiredProperties(this);
    }
    getDetails() {
        return `ID: ${this.id} | Name: ${this.name} | Email: ${this.email} | Salary: $${this.salary} | Status: ${this.status}`;
    }
};
__decorate([
    Required
], Employee.prototype, "id", void 0);
__decorate([
    Required
], Employee.prototype, "name", void 0);
__decorate([
    Required
], Employee.prototype, "email", void 0);
Employee = __decorate([
    LogClass
], Employee);
export { Employee };
export default Employee;
//# sourceMappingURL=Employee.js.map