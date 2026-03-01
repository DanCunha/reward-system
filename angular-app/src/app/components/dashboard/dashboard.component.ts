import { Component, OnInit } from '@angular/core';
import { ChildResponse, RewardService } from '../../services/reward.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  children: ChildResponse[] = [];
  isLoading = true;

  constructor(
    private rewardService: RewardService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
    this.loadChildren();
  }

  loadChildren() {
    this.isLoading = true;
    this.rewardService.getChildren().subscribe({
      next: (data) => {
        this.children = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error loading children', err);
        this.snackBar.open('Erro ao carregar crianças do servidor', 'Fechar', { duration: 3000 });
        this.isLoading = false;
      }
    });
  }

  // Activity Mock - Adds an activity directly calling the service logic
  quickAddActivity(childId: string) {
    const title = `Tarefa Extra ${new Date().getTime().toString().substring(8)}`;
    this.rewardService.createActivity(childId, title, "Realizou uma tarefa rápida offline", 10).subscribe({
      next: (act) => {
        this.rewardService.completeActivity(act.id).subscribe({
          next: () => {
            this.snackBar.open(`+10 pontos adicionados!`, 'Uhuul', { duration: 2500 });
            this.loadChildren(); // Reload to update points
          }
        });
      }
    });
  }
}
