import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TunhaycamComponent } from './tunhaycam.component';

describe('TunhaycamComponent', () => {
  let component: TunhaycamComponent;
  let fixture: ComponentFixture<TunhaycamComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TunhaycamComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TunhaycamComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
