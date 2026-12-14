function log(target: any, propertyKey: string, descriptor: PropertyDescriptor) {
  console.log("MethodName:", propertyKey);
  let originalMethod = descriptor.value;
  //   console.log(originalMethod);

  descriptor.value = function (...a: any[]) {
    console.log("method started");
    // let res = originalMethod(this, a);
    // console.log(this);
    if (a[0] == "akbar@gmail.com" && a[1] == "ak@1234") {
      originalMethod.apply(this, a);
    } else {
      console.log("Failed to login");
    }
    console.log("method completed");
    // return res;
  };
}
export class Employee {
  // method decorator
  @log
  login(username: string, password: string) {
    console.log("emp logged in successfully");
  }
}
// let arr=[]
