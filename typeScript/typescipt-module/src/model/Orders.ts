import { OrderType } from "../types/OrdersType.js";

export class Order{
    orderDetails:OrderType;
    protected constructor(orderDetails:OrderType){
    this.orderDetails=orderDetails;
    }
    getOrder(){
        return this.orderDetails;
    }
}