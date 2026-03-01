import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { RewardService, ActivityResponse, ChildResponse } from '../../services/reward.service';

@Component({
  selector: 'app-activity-list',
  templateUrl: './activity-list.component.html',
  styleUrls: ['./activity-list.component.css']
})
export class ActivityListComponent implements OnInit {
  childId: string = '';
  child: ChildResponse | null = null;
  activities: ActivityResponse[] = [];
  activityForm: FormGroup;
  isSubmitting = false;

  constructor(
    private route: ActivatedRoute,
    private rewardService: RewardService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar
  ) {
    this.activityForm = this.fb.group({
      title: ['', Validators.required],
      description: [''],
      points: [10, [Validators.required, Validators.min(1)]]
    });
  }

  ngOnInit(): void {
    this.childId = this.route.snapshot.paramMap.get('childId') || '';
    if (this.childId) {
      this.loadChildData();
      this.loadActivities();
    }
  }

  loadChildData() {
    this.rewardService.getChildren().subscribe({
      next: (children) => {
        this.child = children.find(c => c.id === this.childId) || null;
      }
    });
  }

  loadActivities() {
    this.rewardService.getActivitiesByChildId(this.childId).subscribe({
      next: (data) => {
        this.activities = data;
      },
      error: () => {
        this.snackBar.open('Erro ao carregar atividades', 'Fechar', { duration: 3000 });
      }
    });
  }

  onSubmit() {
    if (this.activityForm.valid) {
      this.isSubmitting = true;
      const { title, description, points } = this.activityForm.value;

      this.rewardService.createActivity(this.childId, title, description, points).subscribe({
        next: () => {
          this.snackBar.open('Atividade cadastrada!', 'OK', { duration: 2500 });
          this.activityForm.reset({ points: 10 });
          this.isSubmitting = false;
          this.loadActivities();
        },
        error: () => {
          this.snackBar.open('Erro ao criar.', 'OK', { duration: 3000 });
          this.isSubmitting = false;
        }
      });
    }
  }

  completeActivity(id: string) {
    this.rewardService.completeActivity(id).subscribe({
      next: () => {
        this.snackBar.open('Atividade concluída!', 'OK', { duration: 2500 });
        this.loadActivities();
        this.loadChildData(); // reload points balance
      }
    });
  }

  deleteActivity(id: string) {
    if (confirm('Tem certeza que deseja apagar esta atividade?')) {
      this.rewardService.deleteActivity(id).subscribe({
        next: () => {
          this.snackBar.open('Atividade apagada!', 'OK', { duration: 2500 });
          this.loadActivities();
        },
        error: (err) => {
          this.snackBar.open('Erro ao apagar. Ela já foi concluída?', 'OK', { duration: 3000 });
        }
      });
    }
  }
}
