import { useState } from 'react'

// Side til at logge ind eller oprette en bruger.
// notice er en besked, fx "Din session er udløbet".
function LoginPage({ notice, onLogin, onCreateUser, onResendConfirmation}) {
  const [loginForm, setLoginForm] = useState({ email: '', password: '' })
  const [userForm, setUserForm] = useState({ navn: '', email: '', password: '' })
  const [resendEmail, setResendEmail] = useState('')

  function submitResend(event) {
    event.preventDefault()
    onResendConfirmation(resendEmail.trim())
  }

  function submitLogin(event) {
    event.preventDefault()
    onLogin(loginForm.email, loginForm.password)
  }

  function submitCreateUser(event) //Kontrollere email formalia
  {event.preventDefault()

  const email = userForm.email.trim().toLowerCase()

  const validAUEmail =
    email.endsWith('@post.au.dk') ||
    email.endsWith('@uni.au.dk')

  if (!validAUEmail) {
    alert('Du skal anvende en gyldig AU-emailadresse.')
    return
  }

  onCreateUser({
    ...userForm,
    email
  })
  }

  return (
    <>
      {notice && <div className="notice error wide">{notice}</div>}

      <section className="panel login-panel">
        <h2>Log ind</h2>
        <form onSubmit={submitLogin}>
          <input required type="email" placeholder="AU-email" value={loginForm.email} onChange={(event) => setLoginForm({ ...loginForm, email: event.target.value })} />
          <input required type="password" placeholder="Password" value={loginForm.password} onChange={(event) => setLoginForm({ ...loginForm, password: event.target.value })} />
          <button type="submit">Log ind</button>
        </form>
      </section>

      <section className="panel login-panel">
        <h2>Opret bruger</h2>
        <p>
          Opret dig med din AU-mail.
          Du vil modtage et aktiveringslink på din email,
          som skal bekræftes, før du kan logge ind.
        </p>
        <form onSubmit={submitCreateUser}>
          <input required placeholder="Navn" value={userForm.navn} onChange={(event) => setUserForm({ ...userForm, navn: event.target.value })} />
          <input required type="email" placeholder="AU-email (@post.au.dk eller uni.au.dk)" autoComplete="email" value={userForm.email} onChange={(event) => setUserForm({ ...userForm, email: event.target.value })} />
          <input required minLength="6" type="password" placeholder="Password" value={userForm.password} onChange={(event) => setUserForm({ ...userForm, password: event.target.value })} />
          <button type="submit">Opret bruger</button>
        </form>
      </section>

      <section className="panel login-panel">
      <h2>Gensend aktiveringsmail</h2>

      <p>
        Har du ikke modtaget din aktiveringsmail?
        Indtast din AU-mail for at få et nyt link.
      </p>

      <form onSubmit={submitResend}>
        <input
          required
          type="email"
          placeholder="Din AU-email"
          value={resendEmail}
          onChange={(event) =>
            setResendEmail(event.target.value)
          }
        />

        <button type="submit">
          Send aktiveringsmail igen
        </button>
      </form>
    </section>
    </>
  )
}

export default LoginPage