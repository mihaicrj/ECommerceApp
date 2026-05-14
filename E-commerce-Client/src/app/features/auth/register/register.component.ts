import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../../core/services/api.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { strongPasswordValidator } from '../../../shared/validators/password.validator';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  registerForm: FormGroup;
  isLoading = false;
  hidePassword = true;

  constructor(
    private fb: FormBuilder,
    private api: ApiService,
    private router: Router,
    private snackBar: MatSnackBar,
  ) {
    this.registerForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, strongPasswordValidator]],
    });
  }

  get passwordError(): string | null {
    const c = this.registerForm.get('password');
    if (!c?.errors) return null;
    if (c.hasError('required')) return 'Password is required';
    if (c.hasError('minlength')) return 'At least 8 characters required';
    if (c.hasError('missingUppercase'))
      return 'Must contain an uppercase letter';
    if (c.hasError('missingLowercase'))
      return 'Must contain a lowercase letter';
    if (c.hasError('missingDigit')) return 'Must contain a number';
    if (c.hasError('missingSpecial')) return 'Must contain a special character';
    return null;
  }

  onSubmit(): void {
    if (this.registerForm.invalid) return;
    this.isLoading = true;
    this.api.post<void>('auth/register', this.registerForm.value).subscribe({
      next: () => {
        this.snackBar.open('Account created! Please sign in.', 'Close', {
          duration: 3000,
        });
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        this.isLoading = false;
        const msg =
          typeof err.error === 'string'
            ? err.error
            : 'Registration failed. Please try again.';
        this.snackBar.open(msg, 'Close', { duration: 4000 });
      },
    });
  }
}
