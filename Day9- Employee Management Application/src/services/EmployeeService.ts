import { Employee, EmployeeIdentifier, EmploymentStatus } from "../models/Employee.js";
import { Department } from "../models/Department.js";
import { LogMethod } from "../decorators/LogMethod.js";

export class EmployeeService {
  private employees: Employee[] = [];
  private departments: Department[] = [];

  public addDepartment(department: Department): void {
    this.departments.push(department);
  }

  @LogMethod
  public addEmployee(employee: Employee, department?: Department): boolean {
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

  @LogMethod
  public updateSalary(employeeId: EmployeeIdentifier, newSalary: number): Employee | undefined {
    const emp = this.employees.find((e) => e.id === employeeId);
    if (!emp) {
      console.log(`-> Employee with ID "${employeeId}" not found.`);
      return undefined;
    }
    emp.salary = newSalary;
    return emp;
  }

  public updateStatus(employeeId: EmployeeIdentifier, status: EmploymentStatus): boolean {
    const emp = this.employees.find((e) => e.id === employeeId);
    if (!emp) return false;
    emp.status = status;
    return true;
  }

  public getAllEmployees(): Employee[] {
    return this.employees;
  }

  public getAllDepartments(): Department[] {
    return this.departments;
  }
}