import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DonGiaComponent } from './don-gia.component';

describe('DonGiaComponent', () => {
  let component: DonGiaComponent;
  let fixture: ComponentFixture<DonGiaComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DonGiaComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DonGiaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
