import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ModalPhanMemComponent } from './modal-phan-mem.component';

describe('ModalPhanMemComponent', () => {
  let component: ModalPhanMemComponent;
  let fixture: ComponentFixture<ModalPhanMemComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ModalPhanMemComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ModalPhanMemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
