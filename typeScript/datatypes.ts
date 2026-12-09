// let myName = "Akbar";
// console.log(myName);

//datatypes
// let age:number=21
// console.log(age);
// age = 23
// console.log(age);

//string
// age="akbar"
// console.log(age);
// console.log(typeof age);

// let collegeName:string="srgec"
// console.log(collegeName);

// const collegeName:string="srgec"
// collegeName = "pvp"
// console.log(collegeName);

// var collegeName:string="srgec"
// collegeName="pvp"
// console.log(collegeName);

// //onject
// let obj={
//     name:"akbar",role:"developer"}
//     console.log(obj);
    
// obj.name="basha"
// console.log(obj);


// let product={
//     name:"",
//     price:"",
//     brand:"",
//     ratings:"",
//     description:""
// }

//interface
// interface ProductTypes{
//     productName:string,
//     price:number,
//     brand:string,
//     ratings:number,
//     description:string

// };
// let productDetails:ProductTypes={
// productName:"",
// price:10,
// brand:"hp",
// ratings:4.5,
// description:""
// }
// console.log(productDetails);
// console.log(typeof productDetails);

//boolean
// let isActive:Boolean=true;
// console.log(isActive);

//Arrays
// let arr:Array<number>=[10,20,30,40,50]
// console.log(arr);

// const arr1:Array<any>=[10,"hello",null]

// let salary:any;
// salary=20;
// salary=true
// console.log(salary);

//unknown
// let address:unknown;
// address="gudivada";
// address=100;
// console.log(address);

//null
// let a:null=null;
// let b:undefined=undefined;
// console.log(typeof a);
// console.log(typeof b);

//class
// class Display{
//     getDetails():number[]{
//         return [10,20,30,40,50]
//     }
// }
// class Display{
//     getDetails():Array<number>{
//         return [10,20,30,40,50]
//     }
// }

// let d1:Display=new Display();
// console.log(d1.getDetails());

//instead of interface we can use this like this
// let stdDeatils:{
//     stdName:string,
//     fees:number,
//     course:string,
//     isActive:boolean}={
//         stdName:"Akbar",
//         fees:10000,
//         course:"Angular",
//         isActive:true
//     }
// console.log(stdDeatils);

//     interface Whatsapp{
//         sendMessage():void;
//         voiceCall():string;
// }
// class WhatsappReleaseVersion implements Whatsapp{

//     sendMessage():void{
//             console.log("sending text");
            
//         };
//         voiceCall():string{
//             return "Voice Call doing "
//         };
// }
// //upcasting
// let v1:Whatsapp=new WhatsappReleaseVersion();
// v1.sendMessage()
// console.log(v1.voiceCall());


// //user defined types 
// type empDetails={
//     empName:string,
//     role:string,
//     skills:string[],
//     address:{city:string,zipcode:number},
//     salary:number
// }
// //union
// let skills=
// console.log(skills);


// interface PersonalDetails{
//     name:string,
//     email:string
// }
// interface officeDetails{
//     cName:string,
//     address:string
// }
// //combination of 2 
// let employeeDetails:PersonalDetails&officeDetails
// employeeDetails={
//     name:"akbar",
//     cName:"HCL",
//     email:"akbar@gmail.com",
//     address:"vijayawada"

// }
// let emp1:empDetails;

