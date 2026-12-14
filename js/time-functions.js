// setInterval()-multiple times 
//let count=0;
// let IntervalId=setInterval(()=>{
//     count++;
//     console.log("set Interval Executing");
//     console.log("Count",count);
//     if(count==15){
//         clearInterval(IntervalId)
//     }
// },1000)

// random OTp generating and terminating after 8 iterations
// let count=0;
// let intervalId=setInterval(()=>{
//     let otp=Math.floor(Math.random()*1000000);
//     if(otp.toString().length==6){
//     count++;
//     console.log("OTP: ",otp);
//     console.log("Count",count);
//     }
//     if(count==8){
            //we need to use only inside the block
//         clearInterval(intervalId)
//     }
// },1000)

//setTimeout()-only once
let id=setTimeout(()=>{
    console.log("Set time out function called"); 
},2000)
clearTimeout(id)