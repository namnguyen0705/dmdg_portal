import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DinhMucComponent } from './dinh-muc.component';

describe('DinhMucComponent', () => {
  let component: DinhMucComponent;
  let fixture: ComponentFixture<DinhMucComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DinhMucComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DinhMucComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
