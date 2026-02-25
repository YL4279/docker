import { Component, inject, DestroyRef } from '@angular/core';
import { DonorService } from '../../../../Services/donor/donor-service';
import { DonorFilter, DonorModel } from '../../../../Models/donor.model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
// PrimeNG Modules
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { ToolbarModule } from 'primeng/toolbar';
import { MessageService, ConfirmationService } from 'primeng/api';
import { ConfirmDialogModule } from 'primeng/confirmdialog';       
import { ToastModule } from 'primeng/toast';
import { TooltipModule } from 'primeng/tooltip';
@Component({
  selector: 'app-donor',
  imports: [FormsModule, CommonModule, TableModule, ButtonModule, DialogModule, InputTextModule, ToolbarModule, ConfirmDialogModule, ToastModule, TooltipModule],
  providers: [MessageService, ConfirmationService],
  templateUrl: './donor.html',
  styleUrl: './donor.scss',
})

export class Donor {

  donorSrv: DonorService = inject(DonorService);
  messageService: MessageService = inject(MessageService);
  confirmationService: ConfirmationService = inject(ConfirmationService);
  private destroyRef = inject(DestroyRef);

  searchId: number = 0;
  donor: DonorModel = {
    id: 0,
    identityNumber: '',
    firstName: '',
    lastName: '',
    address: '',
    email: '',
    phone: '',
  }
  donors: DonorModel[] = [];

  displayDialog: boolean = false;

  dialogHeader: string = 'הוספת תורם';

  myFilter: DonorFilter = {
    name: '',
    email: '',
    giftname: ''
  };

  ngOnInit() {
    this.getAll();
  }

  getEmptyDonor(): DonorModel {
    return {
      id: 0,
      identityNumber: '',
      firstName: '',
      lastName: '',
      address: '',
      email: '',
      phone: '',
    };
  }

  getAll() {
    this.donorSrv.getAll(this.myFilter)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.donors = data;
        },
        error: (err) => console.error('Error loading donors:', err),
      });
  }

  openNew() {
    this.donor = this.getEmptyDonor();
    this.dialogHeader = 'הוספת תורם חדש';
    this.displayDialog = true;
  }

  // פתיחת דיאלוג לעריכה
  editDonor(donor: DonorModel) {
    this.donor = { ...donor };
    this.dialogHeader = 'עריכת פרטי תורם';
    this.displayDialog = true;
  }

  // פונקציה מרכזית לשמירה (מבדילה בין הוספה לעדכון)
  saveDonor() {
    if (this.donor.id && this.donor.id > 0) {
      this.upDate(this.donor);
    } else {
      this.post();
    }
    this.displayDialog = false; // סגירת הדיאלוג
  }
  post() {
    this.donorSrv.post(this.donor)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'נוסף בהצלחה' })
          this.getAll();
        },
        error: (err) => {
          console.error('Error adding donor:', err)
          this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: err.error?.message ?? 'ההוספה נכשלה' })
        },
      });
  }

  upDate(donor: DonorModel) {
    this.donorSrv.update(donor)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'עודכן בהצלחה' });
          this.getAll();
        },
        error: (err) => {
          this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: err.error?.message ?? 'העדכון נכשל' });
          console.error('Error updating donor:', err);
        },
      });
  }

  

  delete(id: number) {
    this.confirmationService.confirm({
      message: 'האם אתה בטוח שברצונך למחוק את תורם : ' + id + '?',
      header: 'אישור מחיקה',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'כן',
      rejectLabel: 'לא',
      accept: () => {
        this.donorSrv.delete(id)
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe({         
          next: () => {
            this.messageService.add({ severity: 'success', summary: 'הצלחה', detail: 'תורם נמחק בהצלחה' });
            console.log('תורם נמחק בהצלחה');
            this.getAll();
          },
          error: (err) => {
            this.messageService.add({ severity: 'error', summary: 'שגיאה', detail: err.error?.message ?? 'המחיקה נכשלה' });
            console.error(err);
          },
        });
      } });
  }

  clearSearch() {
        this.searchId = 0;
        this.getAll();
      }

    }