import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CoquanbanhanhComponent } from './coquanbanhanh.component';

describe('CoquanbanhanhComponent', () => {
  let component: CoquanbanhanhComponent;
  let fixture: ComponentFixture<CoquanbanhanhComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CoquanbanhanhComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CoquanbanhanhComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
