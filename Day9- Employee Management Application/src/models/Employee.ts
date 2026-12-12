import { LogClass } from "../decorators/LogClass.js";
import { Required, validateRequiredProperties } from "../decorators/Required.js";

export type EmploymentStatus = "Active" | "On Leave" | "Terminated";
export type EmployeeIdentifier = number | string;

export interface IEmployee {
  id: EmployeeIdentifier;
  name: string;
  email: string;
  salary: number;
  isFullTime: boolean;
  skills: string[];
  status: EmploymentStatus;
  departmentName?: string;
  address?: {
    city: string;
    country: string;
  };
}

@LogClass
export class Employee implements IEmployee {
  @Required
  public id!: EmployeeIdentifier;

  @Required
  public name!: string;

  @Required
  public email!: string;

  public salary: number;
  public isFullTime: boolean;
  public skills: string[];
  public status: EmploymentStatus;
  public departmentName?: string;
  public address?: { city: string; country: string };

  constructor(data: IEmployee) {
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

  public getDetails(): string {
    return `ID: ${this.id} | Name: ${this.name} | Email: ${this.email} | Salary: $${this.salary} | Status: ${this.status}`;
  }
}

export default Employee;