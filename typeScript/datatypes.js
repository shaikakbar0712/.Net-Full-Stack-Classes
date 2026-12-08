"use strict";
let myName = "Akbar";
console.log(myName);
class WhatsappReleaseVersion {
    sendMessage() {
        console.log("sending text");
    }
    ;
    voiceCall() {
        return "Voice Call doing ";
    }
    ;
}
//upcasting
let v1 = new WhatsappReleaseVersion();
v1.sendMessage();
console.log(v1.voiceCall());
