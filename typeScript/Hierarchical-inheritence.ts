
// abstract class Person {
//     name?: string;
//     age?: number;
//     email?: string;

//     constructor(name: string, age: number, email: string) {
//         this.name = name;
//         this.age = age;
//         this.email = email;
//     }

//     abstract displayDetails(): void;
// }

// class Student extends Person {
//     displayDetails(): void {
//         console.log("Name:", this.name);
//         console.log("Age:", this.age);
//         console.log("Email:", this.email);
//     }

//     study(): void {
//         console.log(`${this.name} studies well`);
//     }

//     writeExam(): void {
//         console.log(`${this.name} completed exams`);
//     }
// }

// class Staff extends Person {
//     displayDetails(): void {
//         console.log("Name:", this.name);
//         console.log("Age:", this.age);
//         console.log("Email:", this.email);
//     }

//     teach(): void {
//         console.log("Staff are teaching well");
//     }

//     evaluate(): void {
//         console.log("Staff are evaluating papers");
//     }
// }

// class Principal extends Person {
//     displayDetails(): void {
//         console.log("Name:", this.name);
//         console.log("Age:", this.age);
//         console.log("Email:", this.email);
//     }

//     manageCollege(): void {
//         console.log("Principal managing college");
//     }
// }

// let s1 = new Student("Rani", 22, "rani@gmail.com");
// s1.displayDetails();
// s1.study();
// s1.writeExam();

// let s2 = new Staff("Ravi", 35, "ravi@gmail.com");
// s2.displayDetails();
// s2.teach();
// s2.evaluate();

// let s3 = new Principal("Akbar", 40, "akbar@gmail.com");
// s3.displayDetails();
// s3.manageCollege();


abstract class Person {
    name?: string;
    age?: number;
    email?: string;

    constructor(name: string, age: number, email: string) {
        this.name = name;
        this.age = age;
        this.email = email;
    }

    abstract displayDetails(): void;
}


abstract class Student extends Person {
    abstract study(): void;
    abstract writeExam(): void;
}

abstract class Staff extends Person {
    abstract teach(): void;
    abstract evaluate(): void;
}


class Principal extends Person {

    displayDetails(): void {
        console.log("Name:", this.name);
        console.log("Age:", this.age);
        console.log("Email:", this.email);
    }


    study(): void {
        console.log(`${this.name} studies well`);
    }

    writeExam(): void {
        console.log(`${this.name} completed exams`);
    }


    teach(): void {
        console.log("Staff are teaching well");
    }

    evaluate(): void {
        console.log("Staff are evaluating papers");
    }

    manageCollege(): void {
        console.log("Principal managing college");
    }
}

// Student and Staff cannot be instantiated because it is abstract.it means you cannot create objects directly for abstract classes using the new keyword


let p1 = new Principal("Akbar", 24, "akbar@gmail.com");

p1.displayDetails();
p1.study();
p1.writeExam();
p1.teach();
p1.evaluate();
p1.manageCollege();

let p2 = new Principal("Akbar shaik", 30, "akbar@gmail.com");

p2.displayDetails();
p2.study();
p2.writeExam();
p2.teach();
p2.evaluate();
p2.manageCollege();
