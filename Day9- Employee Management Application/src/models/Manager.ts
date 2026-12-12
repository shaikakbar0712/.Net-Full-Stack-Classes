import Employee, { IEmployee } from "./Employee.js";

export interface IManager extends IEmployee {
  teamSize: number;
  bonusPercentage?: number;
}

export default class Manager extends Employee implements IManager {
  public teamSize: number;
  public bonusPercentage?: any;

  constructor(data: IManager) {
    super(data);
    this.teamSize = data.teamSize;
    this.bonusPercentage = data.bonusPercentage;
  }

  public calculateTotalCompensation(): number {
    const bonus = this.bonusPercentage ? (this.salary * this.bonusPercentage) / 100 : 0;
    return this.salary + bonus;
  }

  public override getDetails(): string {
    return `${super.getDetails()} | Role: Manager (Team Size: ${this.teamSize})`;
  }
}