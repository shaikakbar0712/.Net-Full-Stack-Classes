import { Employee, EmployeeIdentifier, EmploymentStatus } from "../models/Employee.js";
import { Department } from "../models/Department.js";
export declare class EmployeeService {
    private employees;
    private departments;
    addDepartment(department: Department): void;
    addEmployee(employee: Employee, department?: Department): boolean;
    updateSalary(employeeId: EmployeeIdentifier, newSalary: number): Employee | undefined;
    updateStatus(employeeId: EmployeeIdentifier, status: EmploymentStatus): boolean;
    getAllEmployees(): Employee[];
    getAllDepartments(): Department[];
}
//# sourceMappingURL=EmployeeService.d.ts.map