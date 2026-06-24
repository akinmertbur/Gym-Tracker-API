import { useEffect, useState } from 'react'
import {
  getVolumeByCategory,
  getVolumeBySession,
  getOneRepMaxTrend,
  type VolumeByCategory,
  type VolumeBySession,
  type OneRepMaxPoint,
} from '../api/analytics'

const today = new Date().toISOString().split('T')[0]
const thirtyDaysAgo = new Date(Date.now() - 30 * 86400000).toISOString().split('T')[0]

export default function AnalyticsDashboard() {
  const [from, setFrom] = useState(thirtyDaysAgo)
  const [to, setTo] = useState(today)
  const [catVolume, setCatVolume] = useState<VolumeByCategory[]>([])
  const [sessionVolume, setSessionVolume] = useState<VolumeBySession[]>([])
  const [exerciseId, setExerciseId] = useState(1)
  const [oneRm, setOneRm] = useState<OneRepMaxPoint[]>([])
  const [loading, setLoading] = useState(false)

  const load = async () => {
    setLoading(true)
    try {
      const [cat, sess, rm] = await Promise.all([
        getVolumeByCategory(from, to),
        getVolumeBySession(from, to),
        getOneRepMaxTrend(exerciseId, from, to),
      ])
      setCatVolume(cat)
      setSessionVolume(sess)
      setOneRm(rm)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load() }, [])

  const maxVol = Math.max(...catVolume.map((c) => c.totalVolume), 1)

  return (
    <div className="max-w-4xl mx-auto space-y-6">
      <h2 className="text-2xl font-bold text-white">Analytics Dashboard</h2>

      {/* Filters */}
      <div className="bg-gray-900 border border-gray-800 rounded-2xl p-5 flex flex-wrap gap-4 items-end">
        <div>
          <label className="block text-xs text-gray-400 mb-1">From</label>
          <input type="date" value={from} onChange={(e) => setFrom(e.target.value)}
            className="bg-gray-800 border border-gray-700 text-white text-sm rounded-lg px-3 py-2 focus:outline-none focus:border-emerald-500" />
        </div>
        <div>
          <label className="block text-xs text-gray-400 mb-1">To</label>
          <input type="date" value={to} onChange={(e) => setTo(e.target.value)}
            className="bg-gray-800 border border-gray-700 text-white text-sm rounded-lg px-3 py-2 focus:outline-none focus:border-emerald-500" />
        </div>
        <div>
          <label className="block text-xs text-gray-400 mb-1">Exercise ID (1RM)</label>
          <input type="number" min={1} value={exerciseId} onChange={(e) => setExerciseId(Number(e.target.value))}
            className="w-24 bg-gray-800 border border-gray-700 text-white text-sm rounded-lg px-3 py-2 focus:outline-none focus:border-emerald-500" />
        </div>
        <button onClick={load} disabled={loading}
          className="bg-emerald-500 hover:bg-emerald-400 disabled:opacity-50 text-white font-bold px-6 py-2 rounded-lg text-sm transition-colors">
          {loading ? 'Loading...' : 'Refresh'}
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {/* Volume by Category */}
        <div className="bg-gray-900 border border-gray-800 rounded-2xl p-6">
          <h3 className="text-emerald-400 font-semibold text-sm uppercase tracking-widest mb-4">
            Volume by Muscle Group
          </h3>
          {catVolume.length === 0 ? (
            <p className="text-gray-500 text-sm">No data for this range.</p>
          ) : (
            <div className="space-y-3">
              {catVolume.map((item) => (
                <div key={item.category}>
                  <div className="flex justify-between text-sm mb-1">
                    <span className="text-white">{item.category}</span>
                    <span className="text-gray-400 font-mono">
                      {item.totalVolume.toLocaleString()} kg
                    </span>
                  </div>
                  <div className="h-2 bg-gray-800 rounded-full overflow-hidden">
                    <div
                      className="h-2 bg-emerald-500 rounded-full transition-all"
                      style={{ width: `${(item.totalVolume / maxVol) * 100}%` }}
                    />
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* Volume by Session */}
        <div className="bg-gray-900 border border-gray-800 rounded-2xl p-6">
          <h3 className="text-emerald-400 font-semibold text-sm uppercase tracking-widest mb-4">
            Volume by Session
          </h3>
          {sessionVolume.length === 0 ? (
            <p className="text-gray-500 text-sm">No data for this range.</p>
          ) : (
            <div className="space-y-2 max-h-56 overflow-y-auto pr-1">
              {sessionVolume.map((s) => (
                <div key={s.sessionId} className="flex justify-between items-center bg-gray-800 rounded-lg px-3 py-2">
                  <div>
                    <p className="text-white text-sm font-medium">{s.sessionName}</p>
                    <p className="text-gray-500 text-xs">{new Date(s.date).toLocaleDateString()}</p>
                  </div>
                  <span className="text-emerald-400 font-mono font-bold text-sm">
                    {s.totalVolume.toLocaleString()} kg
                  </span>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>

      {/* 1RM Trend */}
      <div className="bg-gray-900 border border-gray-800 rounded-2xl p-6">
        <h3 className="text-emerald-400 font-semibold text-sm uppercase tracking-widest mb-4">
          Estimated 1RM Trend (Epley Formula)
        </h3>
        {oneRm.length === 0 ? (
          <p className="text-gray-500 text-sm">No data — log sets for this exercise in the date range.</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="text-gray-500 text-left">
                  <th className="pb-2">Date</th>
                  <th className="pb-2">Session</th>
                  <th className="pb-2 text-right">Est. 1RM</th>
                </tr>
              </thead>
              <tbody>
                {oneRm.map((p, i) => {
                  const prev = oneRm[i - 1]
                  const delta = prev ? p.maxOneRepMax - prev.maxOneRepMax : null
                  return (
                    <tr key={p.sessionId} className="border-t border-gray-800">
                      <td className="py-2 text-gray-400">{new Date(p.date).toLocaleDateString()}</td>
                      <td className="py-2 text-white">{p.sessionName}</td>
                      <td className="py-2 text-right">
                        <span className="font-mono font-bold text-white">{p.maxOneRepMax.toFixed(1)} kg</span>
                        {delta !== null && (
                          <span className={`ml-2 text-xs ${delta >= 0 ? 'text-emerald-400' : 'text-red-400'}`}>
                            {delta >= 0 ? '+' : ''}{delta.toFixed(1)}
                          </span>
                        )}
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  )
}
