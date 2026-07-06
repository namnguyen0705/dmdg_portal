import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GiaMayThiCongComponent } from './gia-may-thi-cong.component';

describe('GiaMayThiCongComponent', () => {
  let component: GiaMayThiCongComponent;
  let fixture: ComponentFixture<GiaMayThiCongComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GiaMayThiCongComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GiaMayThiCongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
