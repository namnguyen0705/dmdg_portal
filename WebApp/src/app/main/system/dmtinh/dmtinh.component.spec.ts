import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PhanmemComponent } from './phanmem.component';

describe('PhanmemComponent', () => {
  let component: PhanmemComponent;
  let fixture: ComponentFixture<PhanmemComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PhanmemComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PhanmemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
