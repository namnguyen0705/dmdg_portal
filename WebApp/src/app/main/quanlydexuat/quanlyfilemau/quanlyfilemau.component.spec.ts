import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { QuanlyfilemauComponent } from './quanlyfilemau.component';

describe('QuanlyfilemauComponent', () => {
  let component: QuanlyfilemauComponent;
  let fixture: ComponentFixture<QuanlyfilemauComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ QuanlyfilemauComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(QuanlyfilemauComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
