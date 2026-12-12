import Employee, { IEmployee } from "./Employee.js";
export interface IManager extends IEmployee {
    teamSize: number;
    bonusPercentage?: number;
}
export default class Manager extends Employee implements IManager {
    teamSize: number;
    bonusPercentage?: any;
    constructor(data: IManager);
    calculateTotalCompensation(): number;
    getDetails(): string;
}
//# sourceMappingURL=Manager.d.ts.map