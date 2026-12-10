//multiple
interface PaymentModel{
paymentProcess():void;
// {
//     console.log("Payment process logic present to send and receive payements");
//     }
}

interface StatusModel{
    postStatus():void;
//     {
//         console.log("user post videos and audios,as here status"); 
//     }
 }

interface VoiceModel{
    calling():void;
    // {
    //     console.log("user calling"); 
    // }
    receive():void;
    // {
    //     console.log("user receiving");
    // }
}

interface LocationShareModel{
    liveLocationShare(x:number,y:number):number[];
    // {
    //     return [x,y]     
    // }
    currentocationShare(x:number,y:number):number[];
    // {
    //     return [x,y]     
    // }
}

class StarttApplication implements PaymentModel,StatusModel,VoiceModel,LocationShareModel{
    paymentProcess():void{
    console.log("Payment process logic present to send and receive payements");
    }
        postStatus():void{
        console.log("user post videos and audios,as here status"); 
    }
       calling():void{
        console.log("user calling"); 
    }
    receive():void {
        console.log("user receiving");
    }
      liveLocationShare(x:number,y:number):number[]{
        return [x,y]     
    }
    currentocationShare(x:number,y:number):number[]{
        return [x,y]     
    }

    run():void{
        this.paymentProcess();
        this.postStatus();
        this.calling();
        this.receive();
        let currentLocation = this.currentocationShare(522.12,5467.32);
        console.log("currenLocation:",currentLocation);
        let liveLocaton = this.liveLocationShare(4456.45,6675.78);
        console.log("livelocation:",liveLocaton);
    }
}
let r2=new StarttApplication();
r2.run();