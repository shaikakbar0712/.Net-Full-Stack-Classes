let stdDetails={
    name:"akbar",
    fees:50000,
    isActive:true,
    skills:["DI","UI/UX","API integration"],
    address:{
        city:"gudivada",
        zipcode:521356,
        state:"AP"
    },
    phoneNo:null,
    actions:function(){
        console.log("playing game");
        
    }
}

// console.log(stdDetails);

console.log(stdDetails.name);
console.log(stdDetails.skills);
console.log(stdDetails.skills[1]);
console.log(stdDetails.address.city);
stdDetails.actions()

//freez
Object.freeze(stdDetails)


//update value 
stdDetails.name="ak"
stdDetails.skills.push("API testing");
stdDetails.branch="CSE"
console.log(stdDetails);

//delete
delete stdDetails.phoneNo;
console.log(stdDetails);

 //keys
console.log(Object.keys(stdDetails));
console.log(Object.values(stdDetails));
console.table(stdDetails);



