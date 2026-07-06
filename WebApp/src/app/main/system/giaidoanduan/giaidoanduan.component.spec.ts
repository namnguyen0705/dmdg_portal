import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GiaidoanduanComponent } from './giaidoanduan.component';

describe('GiaidoanduanComponent', () => {
  let component: GiaidoanduanComponent;
  let fixture: ComponentFixture<GiaidoanduanComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GiaidoanduanComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GiaidoanduanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
