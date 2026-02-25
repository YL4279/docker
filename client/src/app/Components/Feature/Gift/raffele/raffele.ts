import { Component , inject, OnInit, DestroyRef} from '@angular/core';
import { GiftService } from '../../../../Services/gift/gift-service';
import { MessageService } from 'primeng/api';
import { GiftFilterAdmin, giftModel } from '../../../../Models/gift.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
// PrimeNG Modules
import { ToastModule } from 'primeng/toast';
import { ToolbarModule } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { DataViewModule } from 'primeng/dataview';
import { TagModule } from 'primeng/tag';
import { TooltipModule } from 'primeng/tooltip';
import { CardModule } from 'primeng/card';

@Component({
  selector: 'app-raffele',
  imports: [CommonModule, FormsModule, ToastModule, ToolbarModule, ButtonModule, InputTextModule, DataViewModule, TagModule, TooltipModule, CardModule],
  providers: [MessageService],
  templateUrl: './raffele.html',
  styleUrl: './raffele.scss',
})
export class Raffele implements OnInit {

  giftSrv: GiftService = inject(GiftService);
  messageService: MessageService = inject(MessageService);
  private destroyRef = inject(DestroyRef);
  
  gifts: giftModel[] = [];
  rafflingGiftId: number | null = null;

myFilter: GiftFilterAdmin = {
  }
  
  ngOnInit() {
    this.getAll();
  }

  getAll() {
    this.giftSrv.getAdminGifts(this.myFilter)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.gifts = data;
        },
        error: (err) => {
          console.error('Error loading gifts:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: 'שגיאה בטעינת המתנות: ' + (err.message || err.status)
          });
        }
      });
  }

  performRaffle(giftId: number) {
    this.rafflingGiftId = giftId;
    
    // Simulate raffle animation delay
    setTimeout(() => {
      this.giftSrv.performRaffle(giftId)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (updatedGift) => {
            // עדכון ה-Gift במערך
            const index = this.gifts.findIndex(g => g.id === giftId);
            if (index !== -1) {
              this.gifts[index] = updatedGift;
            }
            
            // Clear raffling state
            setTimeout(() => {
              this.rafflingGiftId = null;
            }, 500);
            
            this.messageService.add({
              severity: 'success',
              summary: '🎉 הגרלה הצליחה!',
              detail: `הזוכה במתנה "${updatedGift.name}" הוא: ${updatedGift.winnerName}`,
              life: 5000
            });
          },
          error: (err) => {
            console.error('Raffle error:', err);
            this.rafflingGiftId = null;
            this.messageService.add({
              severity: 'error',
              summary: 'שגיאה',
              detail: err.error?.message || 'הגרלה נכשלה'
            });
          }
        });
    }, 1000);
  }

  generateReport() {
    this.giftSrv.generateReport()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (blob: Blob) => {
          // Create download link
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `Winners_Report_${new Date().toISOString().slice(0, 10)}.xlsx`;
          link.click();
          window.URL.revokeObjectURL(url);
          
          this.messageService.add({
            severity: 'success',
            summary: '📄 דוח הורד בהצלחה',
            detail: 'קובץ דוח הזוכים הורד למחשב שלך',
            life: 5000
          });
        },
        error: (err: any) => {
          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: err.error?.message || 'הורדת דוח הזוכים נכשלה'
          });
        }
      });
  }
  }
