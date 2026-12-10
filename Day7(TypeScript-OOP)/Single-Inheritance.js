"use strict";
//single 
class Demo {
    title = "Demo Super class";
    display() {
        console.log("this is display method function in Demo class (parent class)");
    }
}
class Test extends Demo {
    //function
    testMethod() {
        console.log("this is test method present in sub class");
    }
}
let t1 = new Test();
t1.display();
t1.testMethod();
console.log(t1.title);
