import { AbstractControl, ValidationErrors } from '@angular/forms';

export function strongPasswordValidator(
  control: AbstractControl,
): ValidationErrors | null {
  const value: string = control.value ?? '';

  if (!value) return null;

  const errors: ValidationErrors = {};

  if (value.length < 8) errors['minlength'] = true;
  if (!/[A-Z]/.test(value)) errors['missingUppercase'] = true;
  if (!/[a-z]/.test(value)) errors['missingLowercase'] = true;
  if (!/[0-9]/.test(value)) errors['missingDigit'] = true;
  if (!/[^A-Za-z0-9]/.test(value)) errors['missingSpecial'] = true;

  return Object.keys(errors).length ? errors : null;
}
