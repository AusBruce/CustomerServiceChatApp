import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { UserManagementComponent } from "../user-management/user-management.component";
import { HasRoleDirective } from '../../_directives/has-role.directive';
import { PhotoManagementComponent } from "../photo-management/photo-management.component";
@Component({
    selector: 'app-admin-panel',
    templateUrl: './admin-panel.component.html',
    styleUrl: './admin-panel.component.css',
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [TabsModule, UserManagementComponent, HasRoleDirective, PhotoManagementComponent]
})



export class AdminPanelComponent {


  
}