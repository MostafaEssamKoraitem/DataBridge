import { Component, signal } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';

@Component({
  selector: 'app-root',
  template: `
    <main>
      <small>ENGINEERING PREVIEW &nbsp; / &nbsp; 01</small>
      <h1>DataBridge</h1>
      <p>Compare two ordered sets of synthetic row keys.</p>
      <section>Source 1, 3, 5 · Target 2, 3, 5</section>
      <button (click)="run()" [disabled]="busy()">{{ busy() ? 'Running…' : 'Run sample' }}</button>
      <div aria-live="polite">@for (row of rows(); track row) { <p>{{ row }}</p> }</div>
    </main>`,
  styles: `
    :host {display:block; min-height:96vh; background:#eef4f6; padding:8vw; box-sizing:border-box}
    main {max-width:660px; margin:auto; padding:6%; background:white; color:#132d46; font:17px/1.65 system-ui}
    small {letter-spacing:2px; color:#006e69; font-weight:700}
    h1 {font-size:clamp(24px,5vw,44px); line-height:1.1}
    section {border-left:4px solid #02867b; padding:14px; background:#edf8f6}
    button {margin:22px 0; background:#153654; color:white; border:none; padding:14px 24px; cursor:pointer}
  `
})
class App {
  readonly busy = signal(false);
  readonly rows = signal<string[]>([]);

  async run() {
    this.busy.set(true);
    try {
      const response = await fetch('/api/v1/demo');
      if (!response.ok) throw new Error();
      this.rows.set((await response.json()).results);
    } catch {
      this.rows.set(['Sample unavailable. Check that the local API is running.']);
    } finally {
      this.busy.set(false);
    }
  }
}

bootstrapApplication(App).catch(console.error);
