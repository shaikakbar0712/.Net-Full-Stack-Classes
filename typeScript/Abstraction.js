"use strict";
class PaymentProcess {
    UPI(totalPrice) {
        console.log(totalPrice, "Payment Process using UPI");
    }
    netBanking(totalPrice) {
        console.log(totalPrice, "Payment Process using netBanking");
    }
    cardPayment(totalPrice) {
        console.log(totalPrice, "Payment Process using card");
    }
}
let pm1 = new PaymentProcess();
pm1.UPI(99999);
pm1.cardPayment(45678);
pm1.netBanking(2765);
