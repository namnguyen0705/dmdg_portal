import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SystemhistoryComponent } from './systemhistory.component';

describe('ErrorComponent', () => {
  let component: SystemhistoryComponent;
  let fixture: ComponentFixture<SystemhistoryComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SystemhistoryComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SystemhistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
