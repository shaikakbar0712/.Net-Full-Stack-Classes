import { Component, inject } from '@angular/core';
import { productData } from './../../model/ProductModel';
// import { ProductType } from './../../types/ProductTypes';
import { ProductType } from '../types/ProductTypes';
import { ActivatedRoute } from '@angular/router';
@Component({
  imports: [],
  selector: 'app-products',
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products {
  activatedRoute;
  paramsId: any;
  productDetails: ProductType | any;
  allProducts = productData;

  constructor() {
    this.activatedRoute = inject(ActivatedRoute);
    this.paramsId = this.activatedRoute.snapshot
    this.paramsId = Number(this.paramsId.params.id)

    productData.map((item) => {
      if (item.id == this.paramsId) {
        this.productDetails = item;
      }
    })
  }



  applyFilters() {
    const { min, max } = this.activatedRoute.snapshot.queryParams;
    console.log(min);
    console.log(max);

    this.allProducts = this.allProducts.filter((item) => {
      if (Number(item.price) >= min && Number(item.price )<= max) {
        return item;
      }
      return 0;
    })
  }

}
