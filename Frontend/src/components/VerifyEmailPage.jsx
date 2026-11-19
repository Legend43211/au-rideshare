
import { useEffect, useState } from 'react'
import { apiRequest } from '../api.js'

export default function VerifyEmailPage() {
  const [status, setStatus] = useState('loading')

  // Læs userId og token fra URL'en
  const params = new URLSearchParams(window.location.search)
  const userId = params.get('userId')
  const token = params.get('token')

  useEffect(() => {
    // Kontrollér om linket indeholder nødvendige data
    if (!userId || !token) {
      setStatus('invalid')
      return
    }

    let cancelled = false

    async function verifyEmail() {
      try {
        // Send userId og token til backend
        await apiRequest('/auth/confirm-email', {
          method: 'POST',
          body: JSON.stringify({
            userId,
            token,
          }),
        })

        if (!cancelled) {
          setStatus('success')
        }
      } catch (error) {
        if (cancelled) return

        const errorMessage = error.message || ''

        if (
        error.status === 400 &&
        errorMessage.toLowerCase().includes('udløbet')
        ) {
        setStatus('expired')
        } else if (
        error.status === 400 ||
        error.status === 404
        ) {
        setStatus('invalid')
        } else {
        setStatus('error')
        }
      }
    }

    verifyEmail()

    return () => {
      cancelled = true
    }
  }, [userId, token])

  return (
    <section className="panel login-panel">
      <h2>Bekræft din AU-mail</h2>

      {status === 'loading' && (
        <p>Kontrollerer dit aktiveringslink...</p>
      )}

      {status === 'success' && (
        <div className="notice success">
          Din AU-mail er bekræftet!
          Du kan nu logge ind på AU RideShare.
        </div>
      )}

      {status === 'invalid' && (
        <div className="notice error">
          Aktiveringslinket er ugyldigt
          eller mangler nødvendige oplysninger.
        </div>
      )}

      {status === 'expired' && (
        <div className="notice error">
          Aktiveringslinket er udløbet.
          Du skal anmode om en ny aktiveringsmail.
        </div>
      )}

      {status === 'error' && (
        <div className="notice error">
          Der opstod en fejl under bekræftelsen.
          Prøv igen senere.
        </div>
      )}

      {status !== 'loading' && (
        <button
          type="button"
          onClick={() => window.location.assign('/login')}
        >
          Gå til login
        </button>
      )}
    </section>
  )
}
