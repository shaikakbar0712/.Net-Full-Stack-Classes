function course(target: Function) {
  console.log("Course decorator executing");
  console.log("Class Name", target);
  
}
@course
export class Subject {
  name: string;
  constructor(name: string) {
    this.name = name;
    console.log("subject object is created");
    console.log(name);
    
  }
}

