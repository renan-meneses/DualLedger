import { useProfile } from '../../app/providers'
import type { ProfileType } from '../types'

export function ProfileSwitcher() {
  const { profile, activeProfile, activeCompanyId, setActiveProfile, setActiveCompanyId } = useProfile()

  if (!profile) return null

  function handleChange(type: ProfileType, companyId?: string) {
    setActiveProfile(type)
    setActiveCompanyId(companyId ?? null)
  }

  return (
    <div className="flex items-center gap-2">
      <button
        onClick={() => handleChange('personal')}
        className={`px-3 py-1.5 text-sm rounded-lg border transition-colors ${
          activeProfile === 'personal'
            ? 'bg-blue-600 text-white border-blue-600'
            : 'border-gray-300 dark:border-gray-600 text-gray-700 dark:text-gray-300'
        }`}
      >
        PF - {profile.userName}
      </button>
      {profile.companies.map(c => (
        <button
          key={c.id}
          onClick={() => handleChange('corporate', c.id)}
          className={`px-3 py-1.5 text-sm rounded-lg border transition-colors ${
            activeProfile === 'corporate' && activeCompanyId === c.id
              ? 'bg-emerald-600 text-white border-emerald-600'
              : 'border-gray-300 dark:border-gray-600 text-gray-700 dark:text-gray-300'
          }`}
        >
          PJ - {c.registeredName}
        </button>
      ))}
    </div>
  )
}
