import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function minimumAgeValidator(minimumAge: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;

    if (!value) {
      return null;
    }

    const birthDate = new Date(`${value}T00:00:00`);
    const today = new Date();

    if (Number.isNaN(birthDate.getTime())) {
      return { invalidDate: true };
    }

    if (birthDate > today) {
      return { futureDate: true };
    }

    let age = today.getFullYear() - birthDate.getFullYear();

    const monthDifference = today.getMonth() - birthDate.getMonth();

    if (monthDifference < 0 || (monthDifference === 0 && today.getDate() < birthDate.getDate())) {
      age--;
    }

    return age >= minimumAge ? null : { minimumAge: true };
  };
}
