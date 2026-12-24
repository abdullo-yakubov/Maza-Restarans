import { http, HttpResponse, type JsonBodyType } from 'msw';

export const mockVenues = [
  {
    id: '1',
    name: 'Чойхона Рохат',
    categoryCode: 'teahouse',
    priceLevel: 2,
    avgCheck: 90,
    ratingOverall: 4.6,
    reviewsCount: 120,
    distanceMeters: 740,
    isHalal: true,
    isVerified: true,
    coverUrl: 'https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=300&q=80',
    openNow: true,
    cuisineCodes: ['tajik', 'uzbek'],
    featureCodes: ['terrace', 'live-music'],
  },
  {
    id: '2',
    name: 'Ресторан Яккасарой',
    categoryCode: 'restaurant',
    priceLevel: 3,
    avgCheck: 200,
    ratingOverall: 4.8,
    reviewsCount: 85,
    distanceMeters: 1200,
    isHalal: true,
    isVerified: true,
    coverUrl: 'https://images.unsplash.com/photo-1552566626-52f8b828add9?auto=format&fit=crop&w=300&q=80',
    openNow: true,
    cuisineCodes: ['european', 'asian'],
    featureCodes: ['vip-rooms', 'parking'],
  },
  {
    id: '3',
    name: 'Кафе Шоколадница',
    categoryCode: 'cafe',
    priceLevel: 2,
    avgCheck: 60,
    ratingOverall: 4.3,
    reviewsCount: 210,
    distanceMeters: 450,
    isHalal: false,
    isVerified: false,
    coverUrl: 'https://images.unsplash.com/photo-1544025162-d76694265947?auto=format&fit=crop&w=300&q=80',
    openNow: true,
    cuisineCodes: ['coffee', 'fastfood'],
    featureCodes: ['wifi', 'kids-area'],
  },
];

const mockCollections = [
  { id: 1, nameRu: 'Романтический ужин', nameTj: 'Шоми ошиқона', nameEn: 'Romantic Dinner', type: 'editorial' },
  { id: 2, nameRu: 'Лучший плов', nameTj: 'Оши беҳтарин', nameEn: 'Best Pilaf', type: 'editorial' },
  { id: 3, nameRu: 'Уютные кофейни', nameTj: 'Қаҳвахонаҳои бароҳат', nameEn: 'Cozy Cafes', type: 'editorial' },
];

const mockVenueDetails: Record<string, JsonBodyType> = {
  '1': {
    id: '1',
    name: 'Чойхона Рохат',
    categoryCode: 'teahouse',
    description: 'Легендарная чойхона в самом центре Душанбе с великолепной национальной кухней.',
    address: 'проспект Рудаки 84, Душанбе',
    lat: 38.5798,
    lng: 68.7870,
    avgCheck: 90,
    priceLevel: 2,
    phone: '+992 900 00 00 01',
    isHalal: true,
    hasAlcohol: false,
    isVerified: true,
    capacity: 250,
    ratingOverall: 4.6,
    reviewsCount: 120,
    ratings: { food: 4.7, service: 4.4, atmosphere: 4.8, price: 4.5, cleanliness: 4.5 },
    media: [{ id: 1, type: 'image', url: 'https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=600&q=80', isCover: true, sortOrder: 1 }],
    hours: [{ weekday: 1, openTime: '08:00', closeTime: '23:00', isRamadan: false }],
    openNow: true,
    features: [{ code: 'terrace', nameRu: 'Терраса', nameTj: 'Пешайвон', nameEn: 'Terrace', icon: null }],
    cuisines: [{ code: 'tajik', nameRu: 'Таджикская', nameTj: 'Тоҷикӣ', nameEn: 'Tajik' }],
  },
  '2': {
    id: '2',
    name: 'Ресторан Яккасарой',
    categoryCode: 'restaurant',
    description: 'Изысканный ресторан европейской и азиатской кухни для особых вечеров.',
    address: 'ул. Яккасаройская 12, Душанбе',
    lat: 38.5598,
    lng: 68.7800,
    avgCheck: 200,
    priceLevel: 3,
    phone: '+992 900 00 00 02',
    isHalal: true,
    hasAlcohol: true,
    isVerified: true,
    capacity: 150,
    ratingOverall: 4.8,
    reviewsCount: 85,
    ratings: { food: 4.9, service: 4.8, atmosphere: 4.7, price: 4.2, cleanliness: 4.9 },
    media: [{ id: 2, type: 'image', url: 'https://images.unsplash.com/photo-1552566626-52f8b828add9?auto=format&fit=crop&w=600&q=80', isCover: true, sortOrder: 1 }],
    hours: [{ weekday: 1, openTime: '11:00', closeTime: '00:00', isRamadan: false }],
    openNow: true,
    features: [{ code: 'vip-rooms', nameRu: 'VIP залы', nameTj: 'Толорҳои VIP', nameEn: 'VIP Rooms', icon: null }],
    cuisines: [{ code: 'european', nameRu: 'Европейская', nameTj: 'Аврупоӣ', nameEn: 'European' }],
  },
  '3': {
    id: '3',
    name: 'Кафе Шоколадница',
    categoryCode: 'cafe',
    description: 'Семейное кафе со свежими десертами и вкусным ароматным кофе.',
    address: 'ул. Айни 21, Душанбе',
    lat: 38.5650,
    lng: 68.7950,
    avgCheck: 60,
    priceLevel: 2,
    phone: '+992 900 00 00 03',
    isHalal: false,
    hasAlcohol: false,
    isVerified: false,
    capacity: 60,
    ratingOverall: 4.3,
    reviewsCount: 210,
    ratings: { food: 4.2, service: 4.3, atmosphere: 4.5, price: 4.1, cleanliness: 4.6 },
    media: [{ id: 3, type: 'image', url: 'https://images.unsplash.com/photo-1544025162-d76694265947?auto=format&fit=crop&w=600&q=80', isCover: true, sortOrder: 1 }],
    hours: [{ weekday: 1, openTime: '08:00', closeTime: '22:00', isRamadan: false }],
    openNow: true,
    features: [{ code: 'kids-area', nameRu: 'Детская зона', nameTj: 'Минтақаи кӯдакон', nameEn: 'Kids Area', icon: null }],
    cuisines: [{ code: 'coffee', nameRu: 'Кофейня', nameTj: 'Қаҳвахона', nameEn: 'Cozy Coffee' }],
  },
};

export const assistantHandlers = [
  // Assistant
  http.post('*/api/v1/assistant/suggest', async ({ request }) => {
    const body = (await request.json()) as { query: string; locale?: string };
    const query = body.query.toLowerCase();

    let reply = 'Я помогу вам найти идеальное место в Таджикистане. ';
    let suggestions = mockVenues;
    let quickReplies = [
      'С живой музыкой 🎵',
      'Есть тапчаны 🛋️',
      'Открыто до полуночи 🕛',
    ];

    if (query.includes('свидани') || query.includes('двоих') || query.includes('романтик')) {
      reply = 'Нашёл 3 отличных места для романтического вечера! Все с приятной атмосферой и отличным сервисом:';
      suggestions = [mockVenues[0], mockVenues[1]];
      quickReplies = ['С живой музыкой', 'Тихое место', 'Бюджет до 150 сомони'];
    } else if (query.includes('дет') || query.includes('семь')) {
      reply = 'Для семейного отдыха отлично подойдут места с детской зоной и разнообразным меню:';
      suggestions = [mockVenues[2]];
      quickReplies = ['С игровыми площадками', 'Детское меню', 'Рядом со мной'];
    } else if (query.includes('бюджет') || query.includes('недорого') || query.includes('100')) {
      reply = 'Вот отличные бюджетные варианты, где можно сытно пообедать до 100 сомони:';
      suggestions = [mockVenues[0], mockVenues[2]];
      quickReplies = ['Где плов?', 'Халол', 'Открыто сейчас'];
    }

    return HttpResponse.json({
      suggestions,
      filters: {},
      explanation: reply,
      quickReplies,
    });
  }),

  http.post('*/api/v1/assistant/surprise', async () => {
    const randomIndex = Math.floor(Math.random() * mockVenues.length);
    return HttpResponse.json(mockVenues[randomIndex]);
  }),

  // Catalog / Venues list (Homepage popular/fresh)
  http.get('*/api/v1/venues', () => {
    return HttpResponse.json({
      totalCount: mockVenues.length,
      page: 1,
      pageSize: 20,
      items: mockVenues,
    });
  }),

  // Map locations
  http.get('*/api/v1/venues/map', () => {
    const points = mockVenues.map((v) => ({
      id: v.id,
      name: v.name,
      lat: v.id === '1' ? 38.5798 : v.id === '2' ? 38.5598 : 38.5650,
      lng: v.id === '1' ? 68.7870 : v.id === '2' ? 68.7800 : 68.7950,
      categoryCode: v.categoryCode,
      priceLevel: v.priceLevel,
      ratingOverall: v.ratingOverall,
      isVerified: v.isVerified,
    }));
    return HttpResponse.json({
      points,
      total: points.length,
    });
  }),

  // Collections (Homepage)
  http.get('*/api/v1/collections', () => {
    return HttpResponse.json(mockCollections);
  }),

  // Venue details
  http.get('*/api/v1/venues/:id', ({ params }) => {
    const { id } = params;
    const detail = mockVenueDetails[id as string] || mockVenueDetails['1'];
    return HttpResponse.json(detail);
  }),
];
