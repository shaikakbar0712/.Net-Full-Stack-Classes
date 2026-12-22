import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function emailDomainValidator(allowedDomains: string[]): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const email = String(control.value || '').trim();

    if (!email || !email.includes('@')) {
      return null;
    }

    const domain = email.split('@').pop()?.toLowerCase();

    const allowed = allowedDomains.map((item) => item.toLowerCase());

    if (!domain || !allowed.includes(domain)) {
      return {
        invalidEmailDomain: true,
      };
    }

    return null;
  };
}
