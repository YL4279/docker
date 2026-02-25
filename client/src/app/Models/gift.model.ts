export class giftModel{
    id!: number;
    name!: string;
    description!: string;
    image!: string;
    ticketPrice!:number;
    categoryId!:number;
    categoryName!:string;
    donorId!:number;
    donorName!:string;
    price!:number;
    participantsCount!:number;
    winnerName?:string;   
}
export interface GiftFilter {
  category?: string;            
  ticketPrice?: number;
}
export interface GiftFilterAdmin {
  name?: string;
  donor?: string;
  minPurchases?: number;
}
