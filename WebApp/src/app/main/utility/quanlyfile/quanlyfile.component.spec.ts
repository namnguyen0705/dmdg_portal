import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { QuanlyfileComponent } from './quanlyfile.component';

describe('QuanlyfileComponent', () => {
  let component: QuanlyfileComponent;
  let fixture: ComponentFixture<QuanlyfileComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ QuanlyfileComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(QuanlyfileComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
