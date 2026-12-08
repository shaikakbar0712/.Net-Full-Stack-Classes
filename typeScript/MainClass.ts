class MainClass{
    AtmPin:any=null;
constructor(AtmPin:any){
this.AtmPin=AtmPin;
    }
    public static test(name:string,age:number):void{
console.log(name);
console.log(age);
    }
}
MainClass.test("akbar",22)
let a1=new MainClass(7895)
console.log(a1.AtmPin);
