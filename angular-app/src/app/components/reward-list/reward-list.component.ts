import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { RewardService, ChildResponse } from '../../services/reward.service';

@Component({
  selector: 'app-reward-list',
  templateUrl: './reward-list.component.html',
  styleUrls: ['./reward-list.component.css']
})
export class RewardListComponent implements OnInit {
  children: ChildResponse[] = [];
  rewardForm: FormGroup;
  isSubmitting = false;

  constructor(
    private rewardService: RewardService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar
  ) {
    this.rewardForm = this.fb.group({
      childId: ['', Validators.required],
      rewardName: ['', Validators.required],
      pointsNeeded: ['', [Validators.required, Validators.min(1)]]
    });
  }

  ngOnInit(): void {
    this.loadChildren();
  }

  loadChildren() {
    this.rewardService.getChildren().subscribe({
      next: (data) => this.children = data
    });
  }

  redeemReward() {
    if (this.rewardForm.valid) {
      this.isSubmitting = true;
      const { childId, rewardName, pointsNeeded } = this.rewardForm.value;
      const child = this.children.find(c => c.id === childId);

      if (child && child.pointsBalance < pointsNeeded) {
        this.snackBar.open(`Pontos insuficientes. A criança tem ${child.pointsBalance} pontos.`, 'Erro', { duration: 4000 });
        this.isSubmitting = false;
        return;
      }

      // Mocking the reward creation and instantly redeeming it for UI simplicity
      // In a real scenario, Rewards exist separately.
      this.rewardService.redeemReward(childId, 'mocked-reward-id').subscribe({
        next: () => {
          this.snackBar.open(`Recompensa "${rewardName}" resgatada com sucesso!`, 'Fechar', { duration: 3000 });
          this.isSubmitting = false;
          this.rewardForm.reset();
          this.loadChildren(); // Refresh balances
        },
        error: (err) => {
          console.error('Error redeeming', err);
          this.snackBar.open('Erro ao resgatar. Verifique a API de Recompensas.', 'OK', { duration: 5000 });
          this.isSubmitting = false;
        }
      });
    }
  }
}
