import { Employee } from "./Employee.js";

export interface IDepartment {
  deptId: number;
  deptName: string;
  location: string;
}

export class Department implements IDepartment {
  public deptId: number;
  public deptName: string;
  public location: string;
  private members: Employee[] = [];

  constructor(deptId: number, deptName: string, location: string) {
    this.deptId = deptId;
    this.deptName = deptName;
    this.location = location;
  }

  public assignEmployee(employee: Employee): void {
    employee.departmentName = this.deptName;
    this.members.push(employee);
  }

  public getMembers(): Employee[] {
    return this.members;
  }

  public getSummary(): string {
    return `Department [${this.deptId}]: ${this.deptName} (${this.location}) - Total Members: ${this.members.length}`;
  }
}