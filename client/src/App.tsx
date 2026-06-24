import { useState } from 'react'
import AuthView from './views/AuthView'
import WorkoutLoggerView from './views/WorkoutLoggerView'
import AnalyticsDashboard from './views/AnalyticsDashboard'

type Tab = 'log' | 'analytics'

export default function App() {
  const [token, setToken] = useState(localStorage.getItem('token'))
  const [username, setUsername] = useState(localStorage.getItem('username') ?? '')
  const [activeTab, setActiveTab] = useState<Tab>('log')

  const handleLogin = (t: string, u: string) => {
    localStorage.setItem('token', t)
    localStorage.setItem('username', u)
    setToken(t)
    setUsername(u)
  }

  const handleLogout = () => {
    localStorage.removeItem('token')
    localStorage.removeItem('username')
    setToken(null)
    setUsername('')
  }

  if (!token) return <AuthView onLogin={handleLogin} />

  return (
    <div className="min-h-screen bg-gray-950">
      {/* Navbar */}
      <nav className="bg-gray-900 border-b border-gray-800 px-6 py-4">
        <div className="max-w-4xl mx-auto flex items-center justify-between">
          <span className="text-xl font-black text-white tracking-tight">
            GYM<span className="text-emerald-400">TRACKER</span>
          </span>
          <div className="flex items-center gap-6">
            <div className="flex bg-gray-800 rounded-lg p-1 gap-1">
              {([['log', 'Logger'], ['analytics', 'Analytics']] as const).map(([id, label]) => (
                <button
                  key={id}
                  onClick={() => setActiveTab(id)}
                  className={`px-4 py-1.5 rounded-md text-sm font-semibold transition-all ${
                    activeTab === id
                      ? 'bg-emerald-500 text-white'
                      : 'text-gray-400 hover:text-white'
                  }`}
                >
                  {label}
                </button>
              ))}
            </div>
            <div className="flex items-center gap-3">
              <span className="text-gray-400 text-sm">{username}</span>
              <button
                onClick={handleLogout}
                className="text-xs text-gray-500 hover:text-red-400 transition-colors border border-gray-700 px-3 py-1 rounded-lg"
              >
                Logout
              </button>
            </div>
          </div>
        </div>
      </nav>

      {/* Content */}
      <main className="max-w-4xl mx-auto px-6 py-8">
        {activeTab === 'log' ? <WorkoutLoggerView /> : <AnalyticsDashboard />}
      </main>
    </div>
  )
}
