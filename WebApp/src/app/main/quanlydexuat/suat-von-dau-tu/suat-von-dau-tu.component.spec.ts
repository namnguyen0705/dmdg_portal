import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SuatVonDauTuComponent } from './suat-von-dau-tu.component';

describe('SuatVonDauTuComponent', () => {
  let component: SuatVonDauTuComponent;
  let fixture: ComponentFixture<SuatVonDauTuComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SuatVonDauTuComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SuatVonDauTuComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
