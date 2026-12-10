"use strict";
class ProjectLead {
    id;
    name;
    salary;
    constructor(id, name, salary) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }
    assignTask() {
        console.log("task assignin");
    }
    monitorProject() {
        console.log("monitoring project");
    }
    generateReport() {
        console.log("report generating");
    }
    displayDetails() {
        console.log(`id:${this.id}`);
        console.log(`Name:${this.name}`);
        console.log(`salary:$${this.salary}`);
    }
    calculateSalary(month) {
        console.log(`salary is: ${this.salary * month}`);
    }
    writeCode() {
        console.log("developer writes code");
    }
    debugCode() {
        console.log("developer debugs code");
    }
    manualTesting() {
        console.log("tester manually Testing");
    }
    findBug() {
        console.log("Tester findBugs");
    }
    reviewCode() {
        console.log("code reviewing");
    }
    designSystem() {
        console.log("System designing");
    }
    writeTestScript() {
        console.log("Writing test script");
    }
    executeScript() {
        console.log("executiing script");
    }
}
let emp1 = new ProjectLead(1, "akbar", 20000);
emp1.displayDetails();
emp1.calculateSalary(8);
emp1.assignTask();
emp1.monitorProject();
emp1.generateReport();
emp1.writeCode();
emp1.debugCode();
emp1.manualTesting();
emp1.findBug();
emp1.reviewCode();
emp1.designSystem();
emp1.writeTestScript();
emp1.executeScript();
