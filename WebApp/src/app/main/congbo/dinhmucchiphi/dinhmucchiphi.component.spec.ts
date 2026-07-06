import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DinhmucchiphiComponent } from './dinhmucchiphi.component';

describe('DinhmucchiphiComponent', () => {
  let component: DinhmucchiphiComponent;
  let fixture: ComponentFixture<DinhmucchiphiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DinhmucchiphiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DinhmucchiphiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
