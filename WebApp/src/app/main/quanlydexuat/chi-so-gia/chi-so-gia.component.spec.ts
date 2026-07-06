import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ChiSoGiaComponent } from './chi-so-gia.component';

describe('ChiSoGiaComponent', () => {
  let component: ChiSoGiaComponent;
  let fixture: ComponentFixture<ChiSoGiaComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ChiSoGiaComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ChiSoGiaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
