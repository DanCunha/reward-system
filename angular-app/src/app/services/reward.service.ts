import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface ChildResponse {
    id: string;
    name: string;
    age: number;
    pointsBalance: number;
    createdAt: Date;
}

export interface ActivityResponse {
    id: string;
    childId: string;
    title: string;
    description: string;
    points: number;
    isCompleted: boolean;
    completedAt?: Date;
    createdAt: Date;
}

export interface RewardResponse {
    id: string;
    name: string;
    requiredPoints: number;
    isActive: boolean;
    createdAt: Date;
}

@Injectable({
    providedIn: 'root'
})
export class RewardService {
    private baseUrl = environment.apiUrl;

    constructor(private http: HttpClient) { }

    getChildren(): Observable<ChildResponse[]> {
        return this.http.get<ChildResponse[]>(`${this.baseUrl}/api/children`);
    }

    createChild(name: string, age: number): Observable<ChildResponse> {
        return this.http.post<ChildResponse>(`${this.baseUrl}/api/children`, { name, age });
    }

    createActivity(childId: string, title: string, description: string, points: number): Observable<ActivityResponse> {
        return this.http.post<ActivityResponse>(`${this.baseUrl}/api/activities`, { childId, title, description, points });
    }

    completeActivity(activityId: string): Observable<ActivityResponse> {
        return this.http.post<ActivityResponse>(`${this.baseUrl}/api/activities/${activityId}/complete`, {});
    }

    redeemReward(childId: string, rewardId: string): Observable<any> {
        return this.http.post(`${this.baseUrl}/api/rewards/redeem`, { childId, rewardId });
    }

    getDashboard(): Observable<any> {
        return this.http.get(`${this.baseUrl}/api/dashboard`);
    }
}
