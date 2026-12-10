"use strict";
//multilevel
class Demo1 {
    title = "Demo Super class";
    display() {
        console.log("this is display method function in Demo class (parent class)");
    }
}
class Test1 extends Demo1 {
    testMethod() {
        console.log("this is subclass of Demo");
    }
}
class Project extends Test1 {
    projectProperties() {
        let p2 = new Project();
        // this.display();
        // this.testMethod();
        p2.display();
        p2.testMethod();
        console.log("this is sub class of Test class");
    }
}
let p1 = new Project();
// p1.display();
// p1.testMethod();
p1.projectProperties();
console.log(p1.title);
