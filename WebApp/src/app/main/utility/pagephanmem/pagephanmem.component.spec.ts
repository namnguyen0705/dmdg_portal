import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PagephanmemComponent } from './pagephanmem.component';

describe('PagephanmemComponent', () => {
  let component: PagephanmemComponent;
  let fixture: ComponentFixture<PagephanmemComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PagephanmemComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PagephanmemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
