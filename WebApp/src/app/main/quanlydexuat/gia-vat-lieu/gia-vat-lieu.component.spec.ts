import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GiaVatLieuComponent } from './gia-vat-lieu.component';

describe('GiaVatLieuComponent', () => {
  let component: GiaVatLieuComponent;
  let fixture: ComponentFixture<GiaVatLieuComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GiaVatLieuComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GiaVatLieuComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
