interface Employee{
    id?:number;
    name?:string;
    salary?:number;
displayDetails():void;
calculateSalary(month:number):number;
}

interface Developer extends Employee{
    writeCode():void;
    debugCode():void;
}

interface Test extends Employee{
    manualTesting():void;
    findBug():void;
}

interface SeniorDeveloper extends Developer{
    reviewCode():void;
    designSystem():void;
}
interface AutomationTester extends Test{
    writeTestScript():void;
    executeScript():void;
}

class ProjectLead implements SeniorDeveloper,AutomationTester{
     id:number;
    name:string;
    salary:number;
    constructor(id:number,name:string,salary:number){
        this.id=id;
        this.name=name;
        this.salary=salary;
    }
    assignTask():void{
        console.log("task assignin");  
    }
    monitorProject():void{
        console.log("monitoring project");   
    }
    generateReport():void{
     console.log("report generating");
}
 displayDetails(): void {
     console.log(`id:${this.id}`);
     console.log(`Name:${this.name}`);
     console.log(`salary:$${this.salary}`);
     
 } 
 calculateSalary(month:number):any{
     console.log(`salary is: ${this.salary*month}`);
     
 }
writeCode(): void {
    console.log("developer writes code");
    
}
debugCode(): void {
    console.log("developer debugs code");
}
manualTesting(): void {
    console.log("tester manually Testing");
}
findBug(): void {
    console.log("Tester findBugs");  
}
reviewCode(): void {
    console.log("code reviewing");
    
}
designSystem(): void {
    console.log("System designing");
    
}
writeTestScript(): void {
    console.log("Writing test script");
}
executeScript(): void {
    console.log("executiing script"); 
}
}
let emp1=new ProjectLead(1,"akbar",20000);
emp1.displayDetails()
emp1.calculateSalary(8)
emp1.assignTask();
emp1.monitorProject()
emp1.generateReport()
emp1.writeCode()
emp1.debugCode()
emp1.manualTesting()
emp1.findBug()
emp1.reviewCode()
emp1.designSystem();
emp1.writeTestScript();
emp1.executeScript()


