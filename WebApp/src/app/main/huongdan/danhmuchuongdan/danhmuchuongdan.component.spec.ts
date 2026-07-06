import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DanhmuchuongdanComponent } from './danhmuchuongdan.component';

describe('DanhmuchuongdanComponent', () => {
  let component: DanhmuchuongdanComponent;
  let fixture: ComponentFixture<DanhmuchuongdanComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DanhmuchuongdanComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DanhmuchuongdanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
