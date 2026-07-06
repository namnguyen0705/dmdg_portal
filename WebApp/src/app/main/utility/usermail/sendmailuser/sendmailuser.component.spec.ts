import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SendmailuserComponent } from './sendmailuser.component';

describe('SendmailuserComponent', () => {
  let component: SendmailuserComponent;
  let fixture: ComponentFixture<SendmailuserComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SendmailuserComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SendmailuserComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
