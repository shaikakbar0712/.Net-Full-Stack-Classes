export interface OrderType{
    productName:string;
    orderStatus:string;
    orderDetails:string;
    readonly orderId?:number;
    readonly userId?:number;
    deliveryAddress:string;

}