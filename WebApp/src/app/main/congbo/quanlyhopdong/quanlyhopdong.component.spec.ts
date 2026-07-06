import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { QuanlyhopdongComponent } from './quanlyhopdong.component';

describe('QuanlyhopdongComponent', () => {
  let component: QuanlyhopdongComponent;
  let fixture: ComponentFixture<QuanlyhopdongComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ QuanlyhopdongComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(QuanlyhopdongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
