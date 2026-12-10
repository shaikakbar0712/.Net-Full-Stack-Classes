"use strict";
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
class College {
    name;
    location;
    static c2;
    static count = 0;
    constructor(name, location) {
        this.name = name;
        this.location = location;
    }
    static createObject(name, loc) {
        if (this.count < 1) {
            this.c2 = new College(name, loc);
            this.count++;
            return this.c2;
        }
        else {
            console.log("failed to create object");
            return undefined;
        }
    }
}
let c1 = College.createObject("SRGEC", "GUDLAVALLERU");
console.log(c1);
