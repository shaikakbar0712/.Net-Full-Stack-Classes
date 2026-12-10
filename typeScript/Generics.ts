// function addition<M,N,O>(a:M,b:N,c:O):M|any{
    // return{
    //     aValue:a,
    //     bValue:b,
    //     cValue:c
    // }
    // return a;
    // return [a,b,c];
// }
// console.log(addition<number,string,string>(10,"akbar","sk@gmail.com"))
// console.log(addition<boolean,null,undefined>(true,null,undefined))

// //Generics in arrays
// function Arrays<T>(arr:T[]):T[]{
//     return arr;

// }
// console.log(Arrays<number>([10,20,30,40,50]));

// console.log(Arrays<any>([10,true,{name:"akbar"},"akbar"]));

//Generics in class
class List<T>{
    data?:T;
    list?:any[];
    constructor(data:T){
        this.list=[]
        this.data=data;
    }

    public pushElement<T>(data:T){
        this.list?.push(data)
    }
    getElements():any[]|undefined{
        return this.list;
    }
}

let l1=new List(10)
l1.pushElement(20)
l1.pushElement(true)
l1.pushElement(null)
l1.pushElement("akbar")
console.log(l1.getElements());

let l2:List<number>=new List<number>(20)
l2.pushElement(30)
l2.pushElement(40)
l2.pushElement(50)
l2.pushElement(60)
console.log(l2.getElements());

let l3=new List<String>("hello")
l3.pushElement("js")
l3.pushElement("ts")
l3.pushElement("css")
l3.pushElement("akbar")
console.log(l3.getElements());
