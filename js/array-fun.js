// let arr = [10,20,30,40,50];

// const mapResult=arr.map((x,i,a)=>{
// return x,"-->",i,"-->",a;
// })
// console.log(mapResult);


// const mapResult=arr.map((x)=>{
// return x+5;
// })
// console.log(mapResult);


// let prices=[10,20,30,40,50,554,9978,6768];
// console.log(prices);


// const mapResult = prices.map((x)=>{
//     return x-x/10;
// })
// console.log("discount prices",mapResult);


// let filterPrices = mapResult.filter((cost)=>{
//     return cost>=20&&cost<=10000;
// })
// console.log("filterPrces",filterPrices);


// let products = ["ak","bk","ck","akbar","madhan"];
// let searchName = "a";
// let filterNames = products.filter((name)=>{
//     return name.includes(searchName);
// });
// console.log(filterNames);

// let t = filterPrices.reduce((x,acc)=>{
// return x+acc;
// },100)
// console.log(t);//15778



let originalPrices = [450,20,45,30,65];

const mapResult = originalPrices.map((x)=>{
    return x+150;
}) 
console.log("map prices:",mapResult);


const filteredPrices = mapResult.filter((cost)=>{
    return cost>50&&cost<450;
})
console.log("filterPrices:",filteredPrices);

let sumValue= filteredPrices.reduce((x,a)=>{
    return x+a;
})
console.log("sum:",sumValue);

