import Employee from "./models/Employee.js";
import Manager from "./models/Manager.js";
import { Department } from "./models/Department.js";
import { EmployeeService } from "./types/EmployeeService.js";
console.log("=== 1. INITIALIZING SERVICES & DEPARTMENTS ===");
const service = new EmployeeService();
const engineering = new Department(101, "Engineering", "Hyderabad");
const product = new Department(102, "Product Management", "Bengaluru");
service.addDepartment(engineering);
service.addDepartment(product);
console.log("\n=== 2. CREATING EMPLOYEES & VALIDATING @Required PROPERTIES ===");
const emp1Data = {
    id: "EMP-001",
    name: "Aarav Sharma",
    email: "aarav.sharma@company.com",
    salary: 85000,
    isFullTime: true,
    skills: ["TypeScript", "Node.js", "PostgreSQL"],
    status: "Active",
    address: { city: "Hyderabad", country: "India" }
};
const emp1 = new Employee(emp1Data);
const mgr1 = new Manager({
    id: 1002,
    name: "Priya Nair",
    email: "priya.nair@company.com",
    salary: 120000,
    isFullTime: true,
    skills: ["System Architecture", "Agile", "TypeScript"],
    status: "Active",
    teamSize: 8,
    bonusPercentage: 15
});
// Intentionally invalid employee (missing name and email) to trigger @Required error
const invalidEmp = new Employee({
    id: "EMP-999",
    name: "",
    email: "",
    salary: 50000,
    isFullTime: false,
    skills: ["Testing"],
    status: "On Leave"
});
console.log("\n=== 3. EXECUTING SERVICE METHODS (@LogMethod) ===");
service.addEmployee(emp1, engineering);
service.addEmployee(mgr1, product);
service.addEmployee(invalidEmp, engineering);
console.log("\n--- Updating Salary ---");
service.updateSalary("EMP-001", 95000);
console.log("\n=== 4. FINAL DIRECTORY & DEPARTMENT SUMMARY ===");
service.getAllDepartments().forEach((dept) => {
    console.log(dept.getSummary());
});
console.log("\nRegistered Employees:");
service.getAllEmployees().forEach((emp) => {
    console.log(`- ${emp.getDetails()}`);
});
console.log(`\nManager Total Compensation (${mgr1.name}): $${mgr1.calculateTotalCompensation()}`);
//# sourceMappingURL=main.js.map