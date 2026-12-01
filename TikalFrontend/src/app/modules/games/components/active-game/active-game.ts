import { Component, computed, DestroyRef, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { DialogModule } from 'primeng/dialog';
import { ButtonComponent, PlayerCardComponent, TurnStatusComponent } from 'tikal-ui-components';
import { ActiveGameStore } from '../../stores/active-game/active-game-store';
import { GameBoardComponent } from '../game-board/game-board';

@Component({
  selector: 'tikal-active-game',
  imports: [
    TranslocoDirective,
    DialogModule,
    ButtonComponent,
    PlayerCardComponent,
    TurnStatusComponent,
    GameBoardComponent,
  ],
  templateUrl: './active-game.html',
  styleUrl: './active-game.scss',
  host: {
    '(document:keydown.escape)': 'openMenu()',
  },
})
export class ActiveGameComponent {
  private readonly router = inject(Router);

  readonly activeGameStore = inject(ActiveGameStore);

  readonly boardTiles = computed(() => this.activeGameStore.game()?.tiles ?? []);

  readonly boardPlayers = computed(() => this.activeGameStore.game()?.players ?? []);

  readonly isMenuOpen = signal(false);

  // actions
  readonly isEndingTurn = signal(false);

  readonly isLeaving = signal(false);

  constructor() {
    this.activeGameStore.loadActiveGame();
    this.activeGameStore.connect();

    inject(DestroyRef).onDestroy(() => this.activeGameStore.disconnect());

    effect(() => {
      // the game is over, the players go back to their lobby
      if (this.activeGameStore.isCompleted()) {
        this.router.navigate(['/Lobbies/me']);
        return;
      }

      // covers having no active game on page load and leaving the game
      if (!this.activeGameStore.game() && !this.activeGameStore.isLoading()) {
        this.router.navigate(['/Lobbies']);
      }
    });
  }

  async endTurn(): Promise<void> {
    this.isEndingTurn.set(true);

    await this.activeGameStore.endTurn().finally(() => this.isEndingTurn.set(false));
  }

  openMenu(): void {
    this.isMenuOpen.set(true);
  }

  async leaveGame(): Promise<void> {
    this.isLeaving.set(true);

    // on success the store has no game anymore and the screen goes back to the lobbies
    await this.activeGameStore.leaveGame().finally(() => this.isLeaving.set(false));
  }
}
