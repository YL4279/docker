import { Component, inject, DestroyRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CategoryService } from '../../../../Services/category/category-service';
import { CategoryModel } from '../../../../Models/category.model';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';


// PrimeNG Imports
import { TableModule } from 'primeng/table';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { ToastModule } from 'primeng/toast'; // <--- 1. יבוא המודול
import { MessageService } from 'primeng/api'; // <--- 2. יבוא הסרוויס


@Component({
  selector: 'app-category',
  imports: [FormsModule,CommonModule,TableModule,DialogModule,ButtonModule,InputTextModule,ToastModule],
  providers: [MessageService],
  templateUrl: './category.html',
  styleUrl: './category.scss',
})
export class Category {

  categorySrv:CategoryService = inject(CategoryService)
  private destroyRef = inject(DestroyRef);
  messageService = inject(MessageService) // <--- 3. התחברות לסרוויס  private destroyRef = inject(DestroyRef)
    category: CategoryModel ={
    name:''
  }
  categories:CategoryModel[] = []

  displayAddModal: boolean = false;
  newCategoryName: string = '';

  ngOnInit() {
    this.getAll();
  }
  
  getAll(){
    this.categorySrv.getAll()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next:(data)=>{
          this.categories=data  
        },
        error: (err)=>console.error('Error loading categories:', err)
      })
  }

  showAddDialog() {
    this.newCategoryName = ''; // איפוס השדה
    this.displayAddModal = true;
  }
  
  addCategory() {
    if (this.newCategoryName.trim()) {
      this.category.name = this.newCategoryName;
      this.post();  
      this.displayAddModal = false; // סגירת הדיאלוג
    }
  }
  post(){
    this.categorySrv.post(this.category)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next:(data)=>{
          this.messageService.add({ 
            severity: 'success', 
            summary: 'הצלחה', 
            detail: data.message 
          });
          this.getAll()     
        },
      error:(err)=>{
        console.error(err)
        const errorMsg = err.error?err.error: 'אירעה שגיאה בשמירת הנתונים';

        // הודעת שגיאה למנהל
        this.messageService.add({ 
            severity: 'error', 
            summary: 'שגיאה', 
            detail: errorMsg 
        });      
      }
    })
  }//סיום הPOST

  delete(id:number){
    this.categorySrv.delete(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
      next:(data)=>{
        this.messageService.add({ 
            severity: 'success',
            summary: 'הצלחה', 
            detail: data.message 
        });
        this.getAll();
      },
      error:(err)=>{
        console.error(err)
        const errorMsg = err.error?err.error.message: 'אירעה שגיאה במחיקת הנתונים';
        // הודעת שגיאה למנהל
        this.messageService.add({ 
            severity: 'error', 
            summary: 'שגיאה', 
            detail: errorMsg 
        });      
      }
    })}

  }
