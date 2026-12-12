export class Department {
    constructor(deptId, deptName, location) {
        this.members = [];
        this.deptId = deptId;
        this.deptName = deptName;
        this.location = location;
    }
    assignEmployee(employee) {
        employee.departmentName = this.deptName;
        this.members.push(employee);
    }
    getMembers() {
        return this.members;
    }
    getSummary() {
        return `Department [${this.deptId}]: ${this.deptName} (${this.location}) - Total Members: ${this.members.length}`;
    }
}
//# sourceMappingURL=Department.js.map