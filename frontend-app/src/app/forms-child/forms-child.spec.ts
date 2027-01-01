import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsChild } from './forms-child';

describe('FormsChild', () => {
  let component: FormsChild;
  let fixture: ComponentFixture<FormsChild>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormsChild],
    }).compileComponents();

    fixture = TestBed.createComponent(FormsChild);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
