import { Component, OnDestroy } from '@angular/core';
import { CommonModule, DecimalPipe } from '@angular/common';
import { FaceService, PhotoFile, FaceGroup } from '../services/face.service';
import JSZip from 'jszip';

@Component({
  selector: 'app-photo-organizer',
  standalone: true,
  imports: [CommonModule, DecimalPipe],
  templateUrl: './photo-organizer.component.html',
  styleUrl: './photo-organizer.component.scss',
})
export class PhotoOrganizerComponent implements OnDestroy {
  currentStep = 0;
  isDragOver = false;
  processing = false;
  statusMsg = '';
  progressPct = 0;

  photos: PhotoFile[] = [];
  groups: FaceGroup[] = [];
  pendingPhotos: File[] = [];

  private objectUrls: string[] = [];

  constructor(private faceService: FaceService) {}

  ngOnDestroy() {
    this.objectUrls.forEach(u => URL.revokeObjectURL(u));
  }

  get doneCount() {
    return this.photos.filter(p => p.status === 'done').length;
  }

  onDragOver(e: DragEvent) {
    e.preventDefault();
    this.isDragOver = true;
  }

  onDragLeave() {
    this.isDragOver = false;
  }

  onDrop(e: DragEvent) {
    e.preventDefault();
    this.isDragOver = false;
    const files = Array.from(e.dataTransfer?.files ?? []).filter(f => f.type.startsWith('image/'));
    if (files.length) this.handleFiles(files);
  }

  onFilesSelected(e: Event) {
    const input = e.target as HTMLInputElement;
    const files = Array.from(input.files ?? []).filter(f => f.type.startsWith('image/'));
    if (files.length) this.handleFiles(files);
    input.value = '';
  }

  private handleFiles(files: File[]) {
    this.pendingPhotos = files;
  }

  async startProcessing() {
    if (!this.pendingPhotos.length) return;
    this.processing = true;
    this.currentStep = 1;

    // Build photo objects
    this.photos = this.pendingPhotos.map((file, i) => {
      const url = URL.createObjectURL(file);
      this.objectUrls.push(url);
      return {
        id: `photo-${i}-${file.name}`,
        name: file.name,
        file,
        originalUrl: url,
        status: 'pending',
      } as PhotoFile;
    });
    this.pendingPhotos = [];

    // STEP 1: Resize
    this.statusMsg = 'Redimensionando fotos…';
    for (let i = 0; i < this.photos.length; i++) {
      const photo = this.photos[i];
      photo.status = 'resizing';
      this.progressPct = Math.round((i / this.photos.length) * 100);
      try {
        const blob = await this.faceService.resizePhoto(photo.file);
        photo.resizedBlob = blob;
        const rUrl = URL.createObjectURL(blob);
        this.objectUrls.push(rUrl);
        photo.resizedUrl = rUrl;
        photo.status = 'analyzing';
      } catch {
        photo.status = 'error';
        photo.error = 'Error al redimensionar';
      }
    }

    // STEP 2: Load models + detect faces
    this.currentStep = 2;
    this.progressPct = 0;
    await this.faceService.loadModels(msg => this.statusMsg = msg);
    this.statusMsg = 'Detectando rostros…';

    for (let i = 0; i < this.photos.length; i++) {
      const photo = this.photos[i];
      if (photo.status !== 'analyzing') continue;
      this.progressPct = Math.round((i / this.photos.length) * 100);
      try {
        const blob = photo.resizedBlob ?? photo.file;
        const descriptors = await this.faceService.detectFaces(blob);
        photo.faceDescriptors = descriptors;
        photo.hasFaces = descriptors.length > 0;
        photo.status = 'done';
      } catch {
        photo.status = 'error';
        photo.error = 'Error en análisis facial';
      }
    }

    // STEP 3: Group
    this.statusMsg = 'Agrupando por rostros…';
    const donephotos = this.photos.filter(p => p.status === 'done');
    this.groups = this.faceService.groupByFaces(donephotos);
    this.currentStep = 3;
    this.processing = false;
    this.progressPct = 100;
    this.statusMsg = `${this.groups.length} grupos detectados`;
  }

  groupColor(id: number): string {
    if (id === -1) return '#444';
    const colors = ['#c0392b','#e67e22','#27ae60','#2980b9','#8e44ad','#16a085','#d35400','#2c3e50'];
    return colors[(id - 1) % colors.length];
  }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      pending: 'En espera',
      resizing: 'Redimensionando',
      analyzing: 'Analizando',
      done: 'Listo',
      error: 'Error',
    };
    return map[status] ?? status;
  }

  async downloadGroup(group: FaceGroup) {
    const zip = new JSZip();
    const folder = zip.folder(group.label)!;
    for (const photo of group.photos) {
      const blob = photo.resizedBlob ?? photo.file;
      folder.file(photo.name, blob);
    }
    const content = await zip.generateAsync({ type: 'blob' });
    this.triggerDownload(content, `${group.label}.zip`);
  }

  async downloadAll() {
    const zip = new JSZip();
    for (const group of this.groups) {
      const folder = zip.folder(group.label)!;
      for (const photo of group.photos) {
        const blob = photo.resizedBlob ?? photo.file;
        folder.file(photo.name, blob);
      }
    }
    const content = await zip.generateAsync({ type: 'blob' });
    this.triggerDownload(content, 'FotoSort-resultado.zip');
  }

  private triggerDownload(blob: Blob, filename: string) {
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url; a.download = filename; a.click();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  }

  reset() {
    this.objectUrls.forEach(u => URL.revokeObjectURL(u));
    this.objectUrls = [];
    this.photos = [];
    this.groups = [];
    this.pendingPhotos = [];
    this.currentStep = 0;
    this.processing = false;
    this.statusMsg = '';
    this.progressPct = 0;
  }
}
