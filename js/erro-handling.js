try{
   const a = 10;
    a = 20;
     console.log(a);
}
catch(err){
if(err instanceof ReferenceError){
    console.log("Ref error handled");    
}
if(err instanceof TypeError){
    console.log("TypeError handled");
    
}
}
finally{
    console.log("finally executed");
    
}
console.log("hi hello");
