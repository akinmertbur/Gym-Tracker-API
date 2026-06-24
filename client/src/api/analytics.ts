import api from './client'

export interface VolumeByCategory {
  category: string
  totalVolume: number
}

export interface VolumeBySession {
  sessionId: number
  sessionName: string
  date: string
  totalVolume: number
}

export interface OneRepMaxPoint {
  date: string
  sessionId: number
  sessionName: string
  maxOneRepMax: number
}

export const getVolumeByCategory = (from: string, to: string) =>
  api.get<VolumeByCategory[]>('/analytics/volume', {
    params: { from, to, groupBy: 'category' },
  }).then((r) => r.data)

export const getVolumeBySession = (from: string, to: string) =>
  api.get<VolumeBySession[]>('/analytics/volume', {
    params: { from, to, groupBy: 'session' },
  }).then((r) => r.data)

export const getOneRepMaxTrend = (exerciseId: number, from: string, to: string) =>
  api.get<OneRepMaxPoint[]>('/analytics/1rm', {
    params: { exerciseId, from, to },
  }).then((r) => r.data)
