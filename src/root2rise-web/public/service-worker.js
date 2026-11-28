self.addEventListener('push', event => {
  let data = { title: 'Root2Rise reminder', body: 'A little care goes a long way.', url: '/#/notifications' }
  try { if (event.data) data = { ...data, ...event.data.json() } } catch { /* retain safe fallback message */ }
  event.waitUntil(self.registration.showNotification(data.title, {
    body: data.body,
    icon: '/assets/seedling-hero.jpg',
    badge: '/assets/seedling-hero.jpg',
    tag: data.tag || 'root2rise-reminder',
    data: { url: data.url || '/#/notifications' },
  }))
})

self.addEventListener('notificationclick', event => {
  event.notification.close()
  const target = new URL(event.notification.data?.url || '/#/notifications', self.location.origin).href
  event.waitUntil(self.clients.matchAll({ type: 'window', includeUncontrolled: true }).then(clients => {
    for (const client of clients) {
      if (client.url.startsWith(self.location.origin) && 'focus' in client) return client.focus().then(() => client.navigate(target))
    }
    return self.clients.openWindow(target)
  }))
})
