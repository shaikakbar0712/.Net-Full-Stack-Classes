//anynomous


//function with parameterwhenever we want to giv input to the function then fo with function with

// let addition = function(a=10,b=20){
// // console.log(a+b);
// console.log(b);
// console.log(a);
// return a+b;
// }//updated values can taken to evaluate or execute
// // addition(10,20);
// console.log(addition(50,40));

//normal function - any function that have a normal function name
//with params and with return type 
// function display(x,y,z){
//     console.log("normal function");
//     console.log(x,y,z);
//     return {
//         name:x,role:y,salary:z
//     }  
// }
// const emp1=display("akbar","Developer",200000);
// console.log(emp1);

//[IIf] function call with (); and we can print inside it and need to call immediately in next line 

// (function(username,password) {
//     // let username = "admin@hcl.com";
//     // let password = "admin@123";
//     console.log(username);
//     console.log(password);
//     return username+password;
// })
// ("admin@hcl.com","admin@123");

//arrow function 
// let arrowFunc=(n,m)=>{
// let num = 10;
// console.log(num);
// console.log(n,m);

// console.log("this is arrow function");

// }
// //anything can pass in parameters hoisting is not possible 

// arrowFunc(true,"akbar")
//nested function
//GEC-exeution function is created newly for fucntions
// function outerFun(){
//     let outerNum=10;
//     console.log(num);
    
//     console.log("this is outer function");
//     function innerFunc() {
//         let innerValue=50;
//         console.log(innerValue);
//         console.log(outerNum);
//         console.log("this is inner function");  
//     }
//     innerFunc()
// }
// outerFun()

function login(){
    console.log("User login successful");  
}
function register() {
    console.log("User registered successfully");  
    
}
function homePage(signUp,signIn) {
    console.log("this is home Page");
    
}//callback func
homePage(register(),login());//reg,login are callback funs, homepage is the higher order function

//================================
// function display(getEmpDetails){
//     console.log(getEmpDetails());
//     // console.log(getstdDetails());
//     return getEmpDetails;
    
// }
// let result=display(function(){
// console.log("{name:'akbar',role:'developer',salary:20000,email:'ak0712@gmail.com'}");
// })
// result()

// generator function // we can define no.of vars usisng yeild key word // result comes step by step
// function* generatorFun(){
//         yield a=10;
//         yield b=20;
//         console.log("this is gen");
        

// }

// let result = generatorFun()
// console.log(result.next().value);
// console.log(result.next().value);
// console.log(result.next().value);
// console.log(result.next().value);

