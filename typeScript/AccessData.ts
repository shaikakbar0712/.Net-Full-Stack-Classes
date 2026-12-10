import {CityDetails} from "./access";
class Display extends CityDetails.City{
name:string;
state:string;
constructor(name:string,state:string){
    super(name,state);
    this.name=name;
    this.state=state;
}
displayCity():void{
    let c1=new Display("Vijayawada","AP")
    console.log(c1.name);
    console.log(c1.state);    
}
}
new Display("Vijayawada","AP").displayCity()