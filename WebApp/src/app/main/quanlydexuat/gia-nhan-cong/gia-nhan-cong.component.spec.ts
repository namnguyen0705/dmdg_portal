import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GiaNhanCongComponent } from './gia-nhan-cong.component';

describe('GiaNhanCongComponent', () => {
  let component: GiaNhanCongComponent;
  let fixture: ComponentFixture<GiaNhanCongComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GiaNhanCongComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GiaNhanCongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
