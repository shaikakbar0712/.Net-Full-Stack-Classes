"use strict";
class StarttApplication {
    paymentProcess() {
        console.log("Payment process logic present to send and receive payements");
    }
    postStatus() {
        console.log("user post videos and audios,as here status");
    }
    calling() {
        console.log("user calling");
    }
    receive() {
        console.log("user receiving");
    }
    liveLocationShare(x, y) {
        return [x, y];
    }
    currentocationShare(x, y) {
        return [x, y];
    }
    run() {
        this.paymentProcess();
        this.postStatus();
        this.calling();
        this.receive();
        let currentLocation = this.currentocationShare(522.12, 5467.32);
        console.log("currenLocation:", currentLocation);
        let liveLocaton = this.liveLocationShare(4456.45, 6675.78);
        console.log("livelocation:", liveLocaton);
    }
}
let r2 = new StarttApplication();
r2.run();
