const url = process.env.API_CHECK_URL ?? 'http://localhost:5173/api/categories'

try {
  const response = await fetch(url)
  const body = await response.text()

  if (!response.ok) {
    console.error(`❌ ${url} → ${response.status}`)
    console.error(body.slice(0, 300))
    process.exit(1)
  }

  console.log(`✅ ${url} → ${response.status}`)
  console.log(body.slice(0, 300))
} catch (error) {
  console.error(`❌ Nuk u lidh me ${url}: ${error.message}`)
  console.error('A janë ndezur backend-i (dotnet run) dhe frontend-i (npm run dev)?')
  process.exit(1)
}
