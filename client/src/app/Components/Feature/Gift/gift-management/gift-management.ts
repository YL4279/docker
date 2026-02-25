import { Component, inject, DestroyRef } from '@angular/core';
import { GiftService } from '../../../../Services/gift/gift-service';
import { PurchasesService } from '../../../../Services/purchases/purchases-service';
import { CategoryService } from '../../../../Services/category/category-service';
import { DonorService } from '../../../../Services/donor/donor-service';
import { giftModel, GiftFilterAdmin } from '../../../../Models/gift.model';
import { GiftPurchasersDTO } from '../../../../Models/parchaces.model';
import { CategoryModel } from '../../../../Models/category.model';
import { DonorModel } from '../../../../Models/donor.model';
import { FormControl, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup, FormBuilder, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

// PrimeNG Imports
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { ToolbarModule } from 'primeng/toolbar';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { TooltipModule } from 'primeng/tooltip';
import { DividerModule } from 'primeng/divider';
import { DropdownModule } from 'primeng/dropdown';
import { MessageService, ConfirmationService } from 'primeng/api';

@Component({
  selector: 'app-gift-management',
  imports: [FormsModule, CommonModule, TableModule, ButtonModule, DialogModule, InputTextModule, InputNumberModule, ToolbarModule, ToastModule, ConfirmDialogModule, InputTextareaModule, ReactiveFormsModule, TooltipModule, DividerModule, DropdownModule],
  providers: [MessageService, ConfirmationService],
  templateUrl: './gift-management.html',
  styleUrl: './gift-management.scss',
})
export class GiftManagement {

  giftSrv: GiftService = inject(GiftService);
  messageService: MessageService = inject(MessageService);
  confirmationService: ConfirmationService = inject(ConfirmationService);
  purchasesService: PurchasesService = inject(PurchasesService);
  categorySrv: CategoryService = inject(CategoryService);
  donorSrv: DonorService = inject(DonorService);
  private destroyRef = inject(DestroyRef);
  
  frmGift: FormGroup = new FormGroup({});


  gifts: giftModel[] = [];
  categories: CategoryModel[] = [];
  donors: DonorModel[] = [];
  filter: GiftFilterAdmin = {
    name: '',
    donor: '',
    minPurchases: 0
  };

  purchasesByGift: GiftPurchasersDTO[] = [];
  loadingPurchases: Set<number> = new Set();

  getEmptyGift(): giftModel {
    return {
      id: 0,
      name: '',
      description: '',
      image: '',
      ticketPrice: 0,
      categoryId: 0,
      categoryName: '',
      donorId: 0,
      donorName: '',
      price: 0,
      participantsCount: 0,
    };
  }
  gift: giftModel = this.getEmptyGift();

  giftDialog: boolean = false;
  submitted: boolean = false;
  dialogHeader: string = '';

  ngOnInit() {
    this.loadGifts();
    this.loadCategories();
    this.loadDonors();
  }

  initForm(g?: giftModel): FormGroup {
    return new FormGroup({
      id: new FormControl(g ? g.id : 0),
      name: new FormControl(g ? g.name : '', [Validators.required, Validators.minLength(3)]),
      description: new FormControl(g ? g.description : ''),
      image: new FormControl(g ? g.image : ''),
      ticketPrice: new FormControl(g ? g.ticketPrice : null, [Validators.required, Validators.min(1)]),
      price: new FormControl(g ? g.price : null, [Validators.required, Validators.min(1)]),
      categoryId: new FormControl(g ? g.categoryId : null, [Validators.required]),
      donorId: new FormControl(g ? g.donorId : null, [Validators.required]),
      // שדות לתצוגה בלבד או לוגיקה פנימית
      categoryName: new FormControl(g ? g.categoryName : ''),
      donorName: new FormControl(g ? g.donorName : ''),
      participantsCount: new FormControl(g ? g.participantsCount : 0),
    });
  }

  loadCategories() {
    this.categorySrv.getAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.categories = data;
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: 'טעינת הקטגוריות נכשלה'
          });
        }
      });
  }

  loadDonors() {
    this.donorSrv.getAll({ name: '', email: '', giftname: '' })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.donors = data;
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: 'טעינת התורמים נכשלה'
          });
        }
      });
  }

  loadGifts() {
    this.giftSrv.getAdminGifts(this.filter)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.gifts = res;
        },
        error: (err) => {
          console.error('Failed to load gifts', err.error);
        }
      });
  }

  // פתיחת דיאלוג להוספה
  openNew() {
    this.giftDialog = true;
    this.dialogHeader = 'יצירת מתנה חדשה';
    // יצירת טופס חדש ונקי
    this.frmGift = this.initForm();
  }

  // פתיחת דיאלוג לעריכה
  editGift(gift: giftModel) {
    this.giftDialog = true;
    this.dialogHeader = 'עריכת פרטי מתנה';
    // יצירת טופס המאוכלס בנתוני המתנה
    this.frmGift = this.initForm(gift);
  }

  hideDialog() {
    this.giftDialog = false;
  }

  saveGift() {
    if (this.frmGift.invalid) {
      this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: 'נא למלא את כל שדות החובה בצורה תקינה' });
      this.frmGift.markAllAsTouched();
      return;
    }
    const g: giftModel = this.frmGift.getRawValue();
    if (g.id && g.id > 0) {
      this.gift = g;
      this.updateGift();
    } else {
      this.gift = g;
      this.postGift();
    }
  }
  postGift() {
    this.giftSrv.postGift(this.gift)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'נוסף בהצלחה' });
          this.giftDialog = false;
          this.loadGifts();
        },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: 'ההוספה נכשלה' })
        console.error('Failed to post gift', err.error);
      }
    });
  }

  updateGift() {
    this.giftSrv.updateGift(this.gift)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'עודכן בהצלחה' });
          this.giftDialog = false;
          this.loadGifts();
        },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: err.error?.message ?? 'העדכון נכשל' })
        console.error('Failed to update gift', err.error);
      }
    });
  }

  deleteGift(id: number) {
    this.confirmationService.confirm({
      message: 'האם אתה בטוח שברצונך למחוק את מתנה : ' + id + '?',
      header: 'אישור מחיקה',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'כן',
      rejectLabel: 'לא',
      accept: () => {
        this.giftSrv.deleteGift(id)
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe({
            next: () => {
              this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'מתנה נמחקה בהצלחה' });
              this.loadGifts();
            },
          error: (err) => {
            this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: err.error?.message ?? 'המחיקה נכשלה' })
            console.error('Failed to delete gift', err.error)
          }
        });
      }
    });
  }

  getGiftById(id: number) {
    this.giftSrv.getGiftById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.gift = res;
        },
        error: (err) => {
          console.error('Failed to get gift by ID', err.error);
        }
      });
  }

  clearSearch() {
    this.filter = {
      name: '',
      donor: '',
      minPurchases: 0
    };
    this.loadGifts();
  }

 getPurchasesByGift(giftId: number) {
    // 1. בדיקה אם הנתונים כבר קיימים במערך כדי למנוע קריאה מיותרת
    const existing = this.purchasesByGift.find(p => p.giftId === giftId);
    if (existing) {
        return; 
    }

    // 2. בדיקה אם אנחנו כבר באמצע טעינה של המתנה הזו
    if (this.loadingPurchases.has(giftId)) {
        return;
    }

    // 3. התחלת טעינה
    this.loadingPurchases.add(giftId);

    this.purchasesService.getPurchasesByGift(giftId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res: any) => { // השתמשתי ב-any זמנית כדי לוודא שנתפוס כל מבנה
        
        this.loadingPurchases.delete(giftId); 
      
        if (res) {
            // אם השרת מחזיר מערך (נדיר בחיפוש לפי ID אבל אפשרי)
            if (Array.isArray(res)) {
                 this.purchasesByGift = [...this.purchasesByGift, ...res];
            } 
            // אם השרת מחזיר אובייקט בודד (המקרה הנפוץ)
            else {
                 this.purchasesByGift.push(res);
            }
        }
      },
      error: (err) => {
        console.error(`Failed to get purchases for gift ${giftId}`, err.error);
        
        this.loadingPurchases.delete(giftId);
      }
    });
  }

  getGiftPurchasers(giftId: number): GiftPurchasersDTO | undefined {
    return this.purchasesByGift.find(p => p.giftId === giftId);
  }

  isLoadingPurchases(giftId: number): boolean {
    return this.loadingPurchases.has(giftId);
  }

}
