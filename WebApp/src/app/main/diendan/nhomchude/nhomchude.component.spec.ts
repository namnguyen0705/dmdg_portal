import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { NhomchudeComponent } from './nhomchude.component';

describe('NhomchudeComponent', () => {
  let component: NhomchudeComponent;
  let fixture: ComponentFixture<NhomchudeComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ NhomchudeComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(NhomchudeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
