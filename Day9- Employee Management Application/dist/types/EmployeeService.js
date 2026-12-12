var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { LogMethod } from "../decorators/LogMethod.js";
export class EmployeeService {
    constructor() {
        this.employees = [];
        this.departments = [];
    }
    addDepartment(department) {
        this.departments.push(department);
    }
    addEmployee(employee, department) {
        if (!employee.id || !employee.name.trim() || !employee.email.trim()) {
            console.log(`-> Rejected adding employee due to failed @Required validation.`);
            return false;
        }
        if (department) {
            department.assignEmployee(employee);
        }
        this.employees.push(employee);
        return true;
    }
    updateSalary(employeeId, newSalary) {
        const emp = this.employees.find((e) => e.id === employeeId);
        if (!emp) {
            console.log(`-> Employee with ID "${employeeId}" not found.`);
            return undefined;
        }
        emp.salary = newSalary;
        return emp;
    }
    updateStatus(employeeId, status) {
        const emp = this.employees.find((e) => e.id === employeeId);
        if (!emp)
            return false;
        emp.status = status;
        return true;
    }
    getAllEmployees() {
        return this.employees;
    }
    getAllDepartments() {
        return this.departments;
    }
}
__decorate([
    LogMethod
], EmployeeService.prototype, "addEmployee", null);
__decorate([
    LogMethod
], EmployeeService.prototype, "updateSalary", null);
//# sourceMappingURL=EmployeeService.js.map