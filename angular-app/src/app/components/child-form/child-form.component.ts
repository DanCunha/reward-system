import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { RewardService } from '../../services/reward.service';

@Component({
  selector: 'app-child-form',
  templateUrl: './child-form.component.html',
  styleUrls: ['./child-form.component.css']
})
export class ChildFormComponent {
  childForm: FormGroup;
  isSubmitting = false;

  constructor(
    private fb: FormBuilder,
    private rewardService: RewardService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.childForm = this.fb.group({
      name: ['', Validators.required],
      age: ['', [Validators.required, Validators.min(2)]]
    });
  }

  onSubmit() {
    if (this.childForm.valid) {
      this.isSubmitting = true;
      const { name, age } = this.childForm.value;

      this.rewardService.createChild(name, age).subscribe({
        next: (res) => {
          this.snackBar.open(`Criança ${res.name} cadastrada com sucesso!`, 'Fechar', { duration: 3000 });
          this.router.navigate(['/dashboard']);
        },
        error: (err) => {
          this.snackBar.open('Erro ao cadastrar criança.', 'Fechar', { duration: 3000 });
          this.isSubmitting = false;
        }
      });
    }
  }
}
