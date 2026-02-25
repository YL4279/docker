import { Component, inject, DestroyRef } from '@angular/core';
import { PurchasesService } from '../../../../Services/purchases/purchases-service';
import { PurchaseModel } from '../../../../Models/parchaces.model';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop'; 

import { TableModule } from 'primeng/table';
import { PanelModule } from 'primeng/panel';
import { DataViewModule } from 'primeng/dataview';
import { DividerModule } from 'primeng/divider';
import { TagModule } from 'primeng/tag';

interface GroupedPurchase {
  id: string;
  date: Date;
  items: PurchaseModel[];
  totalAmount: number;
  totalQuantity: number; }

@Component({
  selector: 'app-my-parchace',
  imports: [CommonModule, TableModule, DataViewModule, TagModule, PanelModule, DividerModule],
  templateUrl: './my-parchace.html',
  styleUrl: './my-parchace.scss',
})
export class MyParchace {
  purchaceSrv:PurchasesService = inject(PurchasesService);
  private destroyRef = inject(DestroyRef);
  
  parchaces: PurchaseModel[] = [];

  groupedPurchases: GroupedPurchase[] = [];

  ngOnInit() {
    this.getMyPurchases();
  }

  getMyPurchases() {
    this.purchaceSrv.getMyPurchases()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          if (data && data.length > 0) {
            this.groupPurchases(data);
          }
        },
        error: (err) => {
          console.error('Error fetching purchases:', err.message ? err.message : 'אירעה שגיאה בטעינת ההזמנות');
        }
      });
  };


private groupPurchases(data: PurchaseModel[]) {
    const groups = new Map<string, GroupedPurchase>();

    data.forEach(item => {
      if (!item) return;
      // זיהוי תאריך ושעה (כולל דקות/שניות להפרדת הזמנות)
      let dateKey = 'unknown-date';
      let fullDate = new Date();

      if (item.purchaseDate) {
        const d = new Date(item.purchaseDate);
        if (!isNaN(d.getTime())) {
          dateKey = d.toISOString();
          fullDate = d;
        }
      }

      // יצירת קבוצה חדשה אם צריך
      if (!groups.has(dateKey)) {
        groups.set(dateKey, {
          id: dateKey,
          date: fullDate,
          items: [],
          totalAmount: 0,
          totalQuantity: 0 // <--- אתחול מונה הכמות
        });
      }

      const currentGroup = groups.get(dateKey)!;
      currentGroup.items.push(item);
      
      // חישובים:
      // 1. הוספת המחיר לסכום הכולל
      currentGroup.totalAmount += (item.totalPrice || 0);
      
      // 2. הוספת הכמות לסך הפריטים (ממיר למספר ליתר ביטחון)
      const qty = Number(item.quantity) || 0;
      currentGroup.totalQuantity += qty;
    });

    // מיון לפי תאריך (מהחדש לישן)
    this.groupedPurchases = Array.from(groups.values()).sort((a, b) => {
      const timeA = a.date ? a.date.getTime() : 0;
      const timeB = b.date ? b.date.getTime() : 0;
      return timeB - timeA;
    });
  }

}
