import { Component, input } from '@angular/core';
import { Product } from '../../../core/products.model';
import { MatCard, MatCardContent, MatCardActions } from '@angular/material/card';
import { CurrencyPipe } from '@angular/common';
import { MatIcon } from '@angular/material/icon';
import { MatAnchor, MatButton } from '@angular/material/button';

@Component({
  imports: [
    MatCard,
    MatCardContent,
    CurrencyPipe,
    MatIcon,
    MatCardActions,
    MatAnchor,
    MatButton
],
  selector: 'app-product-item',
  styleUrl: './product-item.css',
  templateUrl: './product-item.html',
})
export class ProductItem {
  public product = input.required<Product>();
}
