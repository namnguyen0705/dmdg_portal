import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { LinhvuchoatdongComponent } from './linhvuchoatdong.component';

describe('LinhvuchoatdongComponent', () => {
  let component: LinhvuchoatdongComponent;
  let fixture: ComponentFixture<LinhvuchoatdongComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ LinhvuchoatdongComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(LinhvuchoatdongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
