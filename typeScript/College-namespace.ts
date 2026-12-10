namespace CollegeManagementSystem{
      interface StudentType{
        name:string;
        age:number;
        branch:string;
        email:string;
        roleNo:string;
      }
      interface TeacherType{
        name:string;
        phone:number;
        role:string;
        email:string;
        address:string;
        salary:number;
      }

    export class Students {
    studentDetais:StudentType;
     constructor( studentDetais:StudentType){
            this.studentDetais=studentDetais;
        }
        public getStudentDetails():StudentType{
            return this.studentDetais;
        }
    }

    export class Teacher {
    teacherDetails:TeacherType;
     constructor( teacherDetails:TeacherType){
            this.teacherDetails=teacherDetails;
        }
         getStudentDetails():TeacherType{
            return this.teacherDetails;
        }
    }
    export function collegeDetails(){
        console.log("welocme to SRGEC");
        
    }
}

let std1= new CollegeManagementSystem.Students({name:"akbar",age:25,branch:"IT",email:"akbar@gmail.com",roleNo:"23481a12q0"})
console.log(std1.getStudentDetails());
