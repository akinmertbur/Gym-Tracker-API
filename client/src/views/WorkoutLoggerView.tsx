import { useState } from 'react'
import { createSession } from '../api/sessions'
import api from '../api/client'

interface Exercise {
  id: number
  name: string
}

interface Category {
  id: number
  name: string
  exercises: Exercise[]
}

interface SetRow {
  exerciseId: number
  setNumber: number
  reps: number
  weight: number
}

export default function WorkoutLoggerView() {
  const [sessionName, setSessionName] = useState('')
  const [sessionDate, setSessionDate] = useState(
    new Date().toISOString().split('T')[0]
  )
  const [notes, setNotes] = useState('')
  const [categories, setCategories] = useState<Category[]>([])
  const [sets, setSets] = useState<SetRow[]>([
    { exerciseId: 0, setNumber: 1, reps: 0, weight: 0 },
  ])
  const [saved, setSaved] = useState(false)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [catLoaded, setCatLoaded] = useState(false)

  const loadCategories = async () => {
    if (catLoaded) return
    const res = await api.get<Category[]>('/categories')
    setCategories(res.data)
    setCatLoaded(true)
    setSets((prev) =>
      prev.map((s) => ({
        ...s,
        exerciseId: res.data[0]?.exercises[0]?.id ?? 0,
      }))
    )
  }

  const addSet = () =>
    setSets((prev) => [
      ...prev,
      { exerciseId: prev[prev.length - 1]?.exerciseId ?? 0, setNumber: prev.length + 1, reps: 0, weight: 0 },
    ])

  const removeSet = (i: number) =>
    setSets((prev) => prev.filter((_, idx) => idx !== i).map((s, idx) => ({ ...s, setNumber: idx + 1 })))

  const updateSet = (i: number, field: keyof SetRow, value: number) =>
    setSets((prev) => prev.map((s, idx) => (idx === i ? { ...s, [field]: value } : s)))

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      const session = await createSession({
        name: sessionName,
        date: new Date(sessionDate).toISOString(),
        notes: notes || undefined,
      })
      for (const set of sets) {
        if (set.exerciseId && set.reps > 0 && set.weight > 0) {
          await api.post(`/sessions/${session.id}/sets`, set)
        }
      }
      setSaved(true)
      setSessionName('')
      setNotes('')
      setSets([{ exerciseId: categories[0]?.exercises[0]?.id ?? 0, setNumber: 1, reps: 0, weight: 0 }])
      setTimeout(() => setSaved(false), 3000)
    } catch {
      setError('Failed to save session. Check all fields.')
    } finally {
      setLoading(false)
    }
  }

  const allExercises = categories.flatMap((c) =>
    c.exercises.map((ex) => ({ ...ex, category: c.name }))
  )

  return (
    <div className="max-w-2xl mx-auto">
      <h2 className="text-2xl font-bold text-white mb-6">Log Workout Session</h2>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="bg-gray-900 border border-gray-800 rounded-2xl p-6 space-y-4">
          <h3 className="text-emerald-400 font-semibold text-sm uppercase tracking-widest">Session Details</h3>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm text-gray-400 mb-1">Session Name</label>
              <input
                value={sessionName}
                onChange={(e) => setSessionName(e.target.value)}
                required
                placeholder="Thursday Push Day"
                className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-emerald-500 transition-colors"
              />
            </div>
            <div>
              <label className="block text-sm text-gray-400 mb-1">Date</label>
              <input
                type="date"
                value={sessionDate}
                onChange={(e) => setSessionDate(e.target.value)}
                required
                className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-emerald-500 transition-colors"
              />
            </div>
          </div>
          <div>
            <label className="block text-sm text-gray-400 mb-1">Notes (optional)</label>
            <input
              value={notes}
              onChange={(e) => setNotes(e.target.value)}
              placeholder="Felt strong today..."
              className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-emerald-500 transition-colors"
            />
          </div>
        </div>

        <div className="bg-gray-900 border border-gray-800 rounded-2xl p-6 space-y-4">
          <div className="flex items-center justify-between">
            <h3 className="text-emerald-400 font-semibold text-sm uppercase tracking-widest">Sets</h3>
            {!catLoaded && (
              <button
                type="button"
                onClick={loadCategories}
                className="text-xs text-gray-400 hover:text-emerald-400 border border-gray-700 px-3 py-1 rounded-lg transition-colors"
              >
                Load Exercises
              </button>
            )}
          </div>

          <div className="grid grid-cols-12 gap-2 text-xs text-gray-500 px-1">
            <span className="col-span-1">#</span>
            <span className="col-span-4">Exercise</span>
            <span className="col-span-3 text-center">Reps</span>
            <span className="col-span-3 text-center">Weight (kg)</span>
            <span className="col-span-1"></span>
          </div>

          {sets.map((set, i) => (
            <div key={i} className="grid grid-cols-12 gap-2 items-center">
              <span className="col-span-1 text-gray-500 text-sm font-mono">{set.setNumber}</span>
              <select
                value={set.exerciseId}
                onChange={(e) => updateSet(i, 'exerciseId', Number(e.target.value))}
                className="col-span-4 bg-gray-800 border border-gray-700 text-white text-sm rounded-lg px-2 py-2 focus:outline-none focus:border-emerald-500"
              >
                {allExercises.length === 0 && <option value={0}>Load exercises...</option>}
                {allExercises.map((ex) => (
                  <option key={ex.id} value={ex.id}>
                    {ex.name}
                  </option>
                ))}
              </select>
              <input
                type="number"
                min={1}
                value={set.reps || ''}
                onChange={(e) => updateSet(i, 'reps', Number(e.target.value))}
                placeholder="8"
                className="col-span-3 bg-gray-800 border border-gray-700 text-white text-sm rounded-lg px-2 py-2 text-center focus:outline-none focus:border-emerald-500"
              />
              <input
                type="number"
                min={0.5}
                step={0.5}
                value={set.weight || ''}
                onChange={(e) => updateSet(i, 'weight', Number(e.target.value))}
                placeholder="60"
                className="col-span-3 bg-gray-800 border border-gray-700 text-white text-sm rounded-lg px-2 py-2 text-center focus:outline-none focus:border-emerald-500"
              />
              <button
                type="button"
                onClick={() => removeSet(i)}
                className="col-span-1 text-gray-600 hover:text-red-400 text-lg transition-colors"
              >
                ×
              </button>
            </div>
          ))}

          <button
            type="button"
            onClick={addSet}
            className="w-full border border-dashed border-gray-700 hover:border-emerald-500 text-gray-400 hover:text-emerald-400 rounded-lg py-2.5 text-sm transition-colors"
          >
            + Add Set
          </button>
        </div>

        {error && (
          <p className="text-red-400 text-sm bg-red-950 border border-red-800 rounded-lg px-4 py-2">
            {error}
          </p>
        )}
        {saved && (
          <p className="text-emerald-400 text-sm bg-emerald-950 border border-emerald-800 rounded-lg px-4 py-2">
            Session saved successfully!
          </p>
        )}

        <button
          type="submit"
          disabled={loading}
          className="w-full bg-emerald-500 hover:bg-emerald-400 disabled:opacity-50 text-white font-bold py-3 rounded-xl transition-colors"
        >
          {loading ? 'Saving...' : 'Save Session'}
        </button>
      </form>
    </div>
  )
}
