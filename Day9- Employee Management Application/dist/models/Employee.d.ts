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
export declare class Employee implements IEmployee {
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
    constructor(data: IEmployee);
    getDetails(): string;
}
export default Employee;
//# sourceMappingURL=Employee.d.ts.map