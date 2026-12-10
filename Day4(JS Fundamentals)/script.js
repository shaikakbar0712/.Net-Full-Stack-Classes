
// =====================================
// 1. JAVASCRIPT INTRODUCTION AND TOKENS
// =====================================

// Identifiers: studentName, age
// Keywords: let, const, var
// Literals: "Akbar", 21, true
// Operators: +, -, =, *
// Separators: ; , ( ) { }
// Comments: Single-line and multi-line

let studentName = "Akbar";
let age = 21;
let marks = 90;

console.log("JAVASCRIPT TOKENS");
console.log("Name:", studentName);
console.log("Age:", age);
console.log("Total Marks:", marks + 10);


// =====================================
// 2. VARIABLES
// =====================================

// var: Redeclaration and reassignment allowed

var collegeName = "SRGEC";
var collegeName = "Gudlavalleru Engineering College";
collegeName = "SRGEC";

console.log("\nVARIABLES");
console.log("VAR:", collegeName);


// let: Reassignment allowed, redeclaration not allowed
let semester = 7;
semester = 8;

console.log("LET:", semester);


// const: Cannot be reassigned or redeclared
const department = "Information Technology";

console.log("CONST:", department);


// =====================================
// 3. HOISTING
// =====================================

// VAR hoisting

console.log("\nHOISTING");
console.log("VAR before declaration:", a);

var a = 10;

console.log("VAR after declaration:", a);


// LET hoisting

try {
    console.log(b);
} catch (error) {
    console.log("LET:", error.name);
}

let b = 20;


// CONST hoisting

try {
    console.log(c);
} catch (error) {
    console.log("CONST:", error.name);
}

const c = 30;


// =====================================
// 4. DATA TYPES
// =====================================

console.log("\nDATA TYPES");

let number = 100;
let string = "Akbar";
let boolean = true;
let undefinedValue;
let nullValue = null;
let bigIntValue = 12345678901234567890n;
let symbolValue = Symbol("StudentID");

let student = {
    name: "Akbar",
    age: 21,
    department: "IT"
};

console.log("Number:", typeof number);
console.log("String:", typeof string);
console.log("Boolean:", typeof boolean);
console.log("Undefined:", typeof undefinedValue);
console.log("Null:", typeof nullValue);
console.log("BigInt:", typeof bigIntValue);
console.log("Symbol:", typeof symbolValue);
console.log("Object:", typeof student);


// =====================================
// 5. STUDENT INFORMATION
// =====================================

document.getElementById("name").textContent = student.name;
document.getElementById("rollNumber").textContent = "23481A12Q0";
document.getElementById("department").textContent = student.department;
document.getElementById("college").textContent =
    "Seshadri Rao Gudlavalleru Engineering College";
document.getElementById("cgpa").textContent = "8.63";
document.getElementById("year").textContent = "2026-2027";


// =====================================
// 6. ARRAYS AND ARRAY METHODS
// =====================================

let students = [
    "Akbar", "Rahul", "Priya", "Kiran", "Sneha",
    "Arjun", "Divya", "Ravi", "Anjali", "Suresh"
];

console.log("\nARRAY METHODS");
console.log("Original Array:", students);

document.getElementById("total").textContent = students.length;
document.getElementById("students").textContent = students.join(", ");


// 1. push() - Adds element at the end

let arr1 = [...students];
arr1.push("Harika");
console.log("push():", arr1);


// 2. pop() - Removes last element

let arr2 = [...students];
arr2.pop();
console.log("pop():", arr2);


// 3. shift() - Removes first element

let arr3 = [...students];
arr3.shift();
console.log("shift():", arr3);


// 4. unshift() - Adds element at the beginning

let arr4 = [...students];
arr4.unshift("Teja");
console.log("unshift():", arr4);


// 5. slice() - Extracts selected elements

console.log("slice():", students.slice(1, 4));


// 6. splice() - Adds or removes elements

let arr6 = [...students];
arr6.splice(2, 2, "Varun");
console.log("splice():", arr6);


// 7. indexOf() - Returns element index

console.log("indexOf():", students.indexOf("Priya"));


// 8. includes() - Checks element availability

console.log("includes():", students.includes("Rahul"));


// 9. join() - Converts array into string

console.log("join():", students.join(", "));


// 10. concat() - Combines arrays

console.log("concat():", students.concat(["Manoj", "Pooja"]));


// 11. reverse() - Reverses array

let arr11 = [...students];
arr11.reverse();
console.log("reverse():", arr11);


// 12. sort() - Sorts elements alphabetically

let arr12 = [...students];
arr12.sort();
console.log("sort():", arr12);


// 13. forEach() - Iterates through each element

console.log("forEach():");
students.forEach(function(name) {
    console.log(name);
});


// 14. map() - Creates a new array

let upperNames = students.map(function(name) {
    return name.toUpperCase();
});

console.log("map():", upperNames);


// 15. filter() - Filters based on condition

let filteredNames = students.filter(function(name) {
    return name.length > 5;
});

console.log("filter():", filteredNames);


// 16. find() - Finds first matching element

let foundStudent = students.find(function(name) {
    return name.startsWith("S");
});

console.log("find():", foundStudent);

console.log("\nJavaScript Practical Task Completed!");
