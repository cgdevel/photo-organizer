import { Injectable } from '@angular/core';
import * as faceapi from 'face-api.js';

export interface PhotoFile {
  id: string;
  name: string;
  file: File;
  originalUrl: string;
  resizedBlob?: Blob;
  resizedUrl?: string;
  faceDescriptors?: Float32Array[];
  groupId?: number;
  status: 'pending' | 'resizing' | 'analyzing' | 'done' | 'error';
  error?: string;
  hasFaces?: boolean;
}

export interface FaceGroup {
  id: number;
  label: string;
  photos: PhotoFile[];
  representativeFace?: string;
}

const MODEL_URL = 'https://cdn.jsdelivr.net/npm/@vladmandic/face-api/model';

@Injectable({ providedIn: 'root' })
export class FaceService {
  private modelsLoaded = false;
  private loading = false;

  async loadModels(onProgress?: (msg: string) => void): Promise<void> {
    if (this.modelsLoaded) return;
    if (this.loading) {
      while (this.loading) await new Promise(r => setTimeout(r, 100));
      return;
    }
    this.loading = true;
    try {
      onProgress?.('Cargando detector de rostros...');
      await faceapi.nets.tinyFaceDetector.loadFromUri(MODEL_URL);
      onProgress?.('Cargando modelo de landmarks...');
      await faceapi.nets.faceLandmark68TinyNet.loadFromUri(MODEL_URL);
      onProgress?.('Cargando modelo de reconocimiento...');
      await faceapi.nets.faceRecognitionNet.loadFromUri(MODEL_URL);
      this.modelsLoaded = true;
      onProgress?.('Modelos listos ✓');
    } finally {
      this.loading = false;
    }
  }

  async resizePhoto(file: File, maxPx = 2048): Promise<Blob> {
    return new Promise((resolve, reject) => {
      const img = new Image();
      const url = URL.createObjectURL(file);
      img.onload = () => {
        URL.revokeObjectURL(url);
        const { width, height } = img;
        let nw = width, nh = height;
        if (width > maxPx || height > maxPx) {
          if (width >= height) { nw = maxPx; nh = Math.round(height * maxPx / width); }
          else { nh = maxPx; nw = Math.round(width * maxPx / height); }
        }
        const canvas = document.createElement('canvas');
        canvas.width = nw; canvas.height = nh;
        const ctx = canvas.getContext('2d')!;
        ctx.drawImage(img, 0, 0, nw, nh);
        canvas.toBlob(blob => {
          if (blob) resolve(blob);
          else reject(new Error('No se pudo convertir la imagen'));
        }, file.type || 'image/jpeg', 0.92);
      };
      img.onerror = () => { URL.revokeObjectURL(url); reject(new Error('Error cargando imagen')); };
      img.src = url;
    });
  }

  async detectFaces(imageBlob: Blob): Promise<Float32Array[]> {
    const img = await faceapi.bufferToImage(imageBlob);
    const detections = await faceapi
      .detectAllFaces(img, new faceapi.TinyFaceDetectorOptions({ scoreThreshold: 0.4 }))
      .withFaceLandmarks(true)
      .withFaceDescriptors();
    return detections.map(d => d.descriptor);
  }

  groupByFaces(photos: PhotoFile[], threshold = 0.5): FaceGroup[] {
    const groups: FaceGroup[] = [];
    const noFaceGroup: FaceGroup = { id: -1, label: 'Sin rostros', photos: [] };

    for (const photo of photos) {
      if (!photo.faceDescriptors || photo.faceDescriptors.length === 0) {
        noFaceGroup.photos.push(photo);
        photo.groupId = -1;
        continue;
      }

      let bestGroup: FaceGroup | null = null;
      let bestDist = Infinity;

      for (const group of groups) {
        const refPhoto = group.photos.find(p => p.faceDescriptors?.length);
        if (!refPhoto?.faceDescriptors) continue;
        for (const desc of photo.faceDescriptors) {
          for (const refDesc of refPhoto.faceDescriptors) {
            const dist = faceapi.euclideanDistance(desc, refDesc);
            if (dist < bestDist) { bestDist = dist; bestGroup = group; }
          }
        }
      }

      if (bestGroup && bestDist <= threshold) {
        bestGroup.photos.push(photo);
        photo.groupId = bestGroup.id;
      } else {
        const newGroup: FaceGroup = { id: groups.length + 1, label: `Persona ${groups.length + 1}`, photos: [photo] };
        groups.push(newGroup);
        photo.groupId = newGroup.id;
      }
    }

    if (noFaceGroup.photos.length > 0) groups.push(noFaceGroup);
    return groups;
  }
}
