import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SendmailhistoryComponent } from './sendmailhistory.component';

describe('SendmailhistoryComponent', () => {
  let component: SendmailhistoryComponent;
  let fixture: ComponentFixture<SendmailhistoryComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SendmailhistoryComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SendmailhistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
