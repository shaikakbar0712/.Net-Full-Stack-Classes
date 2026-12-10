//single 
class Demo{
     title:string="Demo Super class"
     display():void{
        console.log("this is display method function in Demo class (parent class)");
        
     }
}

class Test extends Demo{
    //function
    testMethod():void{
        console.log("this is test method present in sub class");
        
    }
}
let t1=new Test();
t1.display();
t1.testMethod()
console.log(t1.title);