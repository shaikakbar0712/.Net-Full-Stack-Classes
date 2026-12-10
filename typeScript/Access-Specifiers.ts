 //public
// class College{
//    public name?:string;
//    public location?:string;

//    public constructor(name:string,location:string){
//     this.name=name;
//     this.location=location;
//    }
//    public getLocation():string|undefined{
//     return this.location;
//    }
// }
// let c1=new College("SRGEC","GUDLAVALLERU")
// console.log(c1.getLocation());

//private
// class College{
// private name?:string;
// private location?:string;
// private static c2?:College|undefined;
// private static count:number=0;

// private constructor(name:string,location:string){
//     this.name=name;
//     this.location=location;
//    }

// public static createObject(name:string, loc:string):College|undefined{
//     if(this.count<1){
//         this.c2=new College(name,loc);
//         this.count++;
//         return this.c2;
//     }else{
//         console.log("failed to create object");
//         return undefined;
        
//     }
//    }
// }
// let c1=College.createObject("SRGEC","GUDLAVALLERU")
// console.log(c1);
