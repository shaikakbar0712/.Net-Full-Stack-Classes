import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function usernameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const username = String(control.value || '');

    if (!username) {
      return null;
    }

    const validUsername = /^[A-Za-z][A-Za-z0-9_]*$/.test(username);

    return validUsername ? null : { invalidUsername: true };
  };
}
