import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TencongviecComponent } from './tencongviec.component';

describe('TencongviecComponent', () => {
  let component: TencongviecComponent;
  let fixture: ComponentFixture<TencongviecComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TencongviecComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TencongviecComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
