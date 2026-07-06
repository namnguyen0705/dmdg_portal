import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DeXuatDinhMucComponent } from './de-xuat-dinh-muc.component';

describe('DeXuatDinhMucComponent', () => {
  let component: DeXuatDinhMucComponent;
  let fixture: ComponentFixture<DeXuatDinhMucComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DeXuatDinhMucComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DeXuatDinhMucComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
