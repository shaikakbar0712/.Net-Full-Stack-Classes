// interface Transaction{
//     totalPrice?:number;
//     UPI(totalPrice:number):void;
//     netBanking(totalPrice:number):void;
//     cardPayment(totalPrice:number):void;
// }

// class PaymentProcess implements Transaction{
//     UPI(totalPrice: number): void {
//         console.log(totalPrice,"Payment Process using UPI");   
//     }
//     netBanking(totalPrice: number): void {
//         console.log(totalPrice,"Payment Process using netBanking");
//     }
//     cardPayment(totalPrice: number): void {
//         console.log(totalPrice,"Payment Process using card");
//     }
// }

// let pm1=new PaymentProcess();
// pm1.UPI(99999);
// pm1.cardPayment(45678);
// pm1.netBanking(2765)


// interface Transaction{
//     totalPrice?:number;
//     UPI(totalPrice:number):void;
//     netBanking(totalPrice:number):void;
//     cardPayment(totalPrice:number):void;
// }

// abstract class UPIPaymentProcess implements Transaction{
//     UPI(totalPrice: number): void {
//         console.log(totalPrice,"Payment Process using UPI");   
// }
//     abstract netBanking(totalPrice:number):void;
//     abstract cardPayment(totalPrice:number):void;
// }
// abstract class NetBankingPaymentProcess extends UPIPaymentProcess{
//     netBanking(totalPrice: number): void {
//         console.log(totalPrice,"Payment Process using netBanking");
//     }
//      abstract cardPayment(totalPrice:number):void;
// }

// abstract class CardPaymentProcess extends NetBankingPaymentProcess{
//      cardPayment(totalPrice: number): void {
//         console.log(totalPrice,"Payment Process using card");
//      }
// }
// class PaymentProcess extends CardPaymentProcess{
   
// }

// let pm1=new PaymentProcess();
// pm1.UPI(99999);
// pm1.cardPayment(45678);
// pm1.netBanking(2765)

interface Transaction{
    totalPrice?:number;
    UPI(totalPrice:number|undefined):void|boolean;
    netBanking(totalPrice:number):void|boolean;
    cardPayment(totalPrice:number):void|boolean;
}

abstract class UPIPaymentProcess implements Transaction{
    UPI(totalPrice: number | undefined): boolean {
        console.log(totalPrice,"Payment Process using UPI");   
        if(Number(totalPrice).valueOf()){
            console.log(Number(totalPrice).valueOf());
            return true    
        }else{
            return false   
        }
}
    abstract netBanking(totalPrice:number):boolean;
    abstract cardPayment(totalPrice:number):boolean;
}
abstract class NetBankingPaymentProcess extends UPIPaymentProcess{
    netBanking(totalPrice: number): boolean {
        console.log(totalPrice,"Payment Process using netBanking");
        return true
    }
     abstract cardPayment(totalPrice:number):boolean;
}

abstract class CardPaymentProcess extends NetBankingPaymentProcess{
     cardPayment(totalPrice: number): boolean {
        console.log(totalPrice,"Payment Process using card");
        return true
     }
}
class PaymentProcess extends CardPaymentProcess{
transactionSuccess(){
    console.log("Transacton Successful");   
}
transactionFailed(){
    console.log("Transacton Failed");   
}
}

let pm1=new PaymentProcess();

if(pm1.UPI(4567))
pm1.UPI(99999);
pm1.cardPayment(45678);
pm1.netBanking(2765)
