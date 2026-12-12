import Employee from "./Employee.js";
export default class Manager extends Employee {
    constructor(data) {
        super(data);
        this.teamSize = data.teamSize;
        this.bonusPercentage = data.bonusPercentage;
    }
    calculateTotalCompensation() {
        const bonus = this.bonusPercentage ? (this.salary * this.bonusPercentage) / 100 : 0;
        return this.salary + bonus;
    }
    getDetails() {
        return `${super.getDetails()} | Role: Manager (Team Size: ${this.teamSize})`;
    }
}
//# sourceMappingURL=Manager.js.map