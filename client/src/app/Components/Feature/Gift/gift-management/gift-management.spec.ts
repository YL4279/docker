import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GiftManagement } from './gift-management';

describe('GiftManagement', () => {
  let component: GiftManagement;
  let fixture: ComponentFixture<GiftManagement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GiftManagement]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GiftManagement);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
