import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { YeucauphanmemComponent } from './yeucauphanmem.component';

describe('YeucauphanmemComponent', () => {
  let component: YeucauphanmemComponent;
  let fixture: ComponentFixture<YeucauphanmemComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ YeucauphanmemComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(YeucauphanmemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
