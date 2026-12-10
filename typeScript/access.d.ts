export declare namespace CityDetails{
    let country:string;
    export abstract class City{
        protected name?:string;
        protected state?:string;
        protected constructor(name:string,state:string)
        protected abstract display():void;
    }
    export function areas():void;
}