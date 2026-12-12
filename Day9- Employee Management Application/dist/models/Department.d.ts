import { Employee } from "./Employee.js";
export interface IDepartment {
    deptId: number;
    deptName: string;
    location: string;
}
export declare class Department implements IDepartment {
    deptId: number;
    deptName: string;
    location: string;
    private members;
    constructor(deptId: number, deptName: string, location: string);
    assignEmployee(employee: Employee): void;
    getMembers(): Employee[];
    getSummary(): string;
}
//# sourceMappingURL=Department.d.ts.map