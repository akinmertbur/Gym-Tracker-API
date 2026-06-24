import api from './client'

export interface WorkoutSet {
  id: number
  exerciseId: number
  exerciseName: string
  categoryName: string
  setNumber: number
  reps: number
  weight: number
}

export interface Session {
  id: number
  name: string
  date: string
  notes?: string
  sets: WorkoutSet[]
}

export const getSessions = () =>
  api.get<Session[]>('/workoutsessions').then((r) => r.data)

export const createSession = (data: { name: string; date: string; notes?: string }) =>
  api.post<Session>('/workoutsessions', data).then((r) => r.data)

export const deleteSession = (id: number) =>
  api.delete(`/workoutsessions/${id}`)

export const addSet = (sessionId: number, data: {
  exerciseId: number
  setNumber: number
  reps: number
  weight: number
}) => api.post(`/sessions/${sessionId}/sets`, data).then((r) => r.data)
