function university(arg: Function) {
  console.log("university decorator executing");
  // console.log("Class Name", target);
}
// class decorator
@university
export class College {
  name: string;
  constructor(name: string) {
    this.name = name;
    console.log(name);

    console.log("University object is created");
  }
}
