import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { LinkwebComponent } from './linkweb.component';

describe('LinkwebComponent', () => {
  let component: LinkwebComponent;
  let fixture: ComponentFixture<LinkwebComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ LinkwebComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(LinkwebComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
