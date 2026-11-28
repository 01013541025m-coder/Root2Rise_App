export const CROPS = [
  {
    id: 'rice',
    name: 'Rice',
    binomial: 'Oryza sativa',
    family: 'Cereal',
    aliases: ['rice'],
    motif: 'grain',
    summary:
      'A warm-season cereal that is usually grown where humidity stays high and water is plentiful.',
    palette: { sky: '#E5F4EA', mist: '#C9E8D4', soil: '#C6A56A', leaf: '#1B4332', accent: '#E3C15A', detail: '#F6E7A8' },
  },
  {
    id: 'maize',
    name: 'Maize',
    binomial: 'Zea mays',
    family: 'Cereal',
    aliases: ['maize', 'corn'],
    motif: 'ear',
    summary:
      'A warm-season grain that responds to fertile soil and steady moisture while the ears are filling.',
    palette: { sky: '#F4F0E2', mist: '#E7E1C8', soil: '#C4A06A', leaf: '#2D6A4F', accent: '#E2B15A', detail: '#F3D48A' },
  },
  {
    id: 'chickpea',
    name: 'Chickpea',
    binomial: 'Cicer arietinum',
    family: 'Pulse',
    aliases: ['chickpea', 'chickpeas', 'gram'],
    motif: 'pod',
    summary:
      'A cool-season pulse suited to moderate rainfall and soils that drain instead of staying waterlogged.',
    palette: { sky: '#F3EFE4', mist: '#E6DCC6', soil: '#C6A56A', leaf: '#3D6B45', accent: '#D7C07A', detail: '#F4E7B8' },
  },
  {
    id: 'kidneybeans',
    name: 'Kidney Beans',
    binomial: 'Phaseolus vulgaris',
    family: 'Pulse',
    aliases: ['kidneybeans', 'kidneybean', 'kidneybeans'],
    motif: 'pod',
    summary:
      'A bush bean that prefers mild temperatures and soils with enough phosphorus that do not stay saturated.',
    palette: { sky: '#F6EEE8', mist: '#EAD9D0', soil: '#C4A06A', leaf: '#2D6A4F', accent: '#A3453A', detail: '#E7B2A4' },
  },
  {
    id: 'pigeonpeas',
    name: 'Pigeon Peas',
    binomial: 'Cajanus cajan',
    family: 'Pulse',
    aliases: ['pigeonpeas', 'pigeonpea', 'redgram', 'arhar'],
    motif: 'pod',
    summary:
      'A deep-rooted pulse that can handle warmer, drier spells once the plants are established.',
    palette: { sky: '#F4F1E6', mist: '#E4E0C8', soil: '#C6A56A', leaf: '#3E6B3A', accent: '#C48A3A', detail: '#E7C48A' },
  },
  {
    id: 'mothbeans',
    name: 'Moth Beans',
    binomial: 'Vigna aconitifolia',
    family: 'Pulse',
    aliases: ['mothbeans', 'mothbean'],
    motif: 'pod',
    summary:
      'A drought-hardy pulse associated with hot conditions, lighter soils, and limited rainfall.',
    palette: { sky: '#F6F1E4', mist: '#E8DCC4', soil: '#C9A66A', leaf: '#6A7A3A', accent: '#C4A05A', detail: '#E6D09A' },
  },
  {
    id: 'mungbean',
    name: 'Mung Bean',
    binomial: 'Vigna radiata',
    family: 'Pulse',
    aliases: ['mungbean', 'mungbeans', 'greengram', 'moong'],
    motif: 'pod',
    summary:
      'A short-season pulse that prefers warmth, moderate rain, and soil that drains freely.',
    palette: { sky: '#E8F5EC', mist: '#D3EBD8', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#7D9A45', detail: '#C5D48A' },
  },
  {
    id: 'blackgram',
    name: 'Black Gram',
    binomial: 'Vigna mungo',
    family: 'Pulse',
    aliases: ['blackgram', 'blackgrams', 'urd', 'urdbean'],
    motif: 'pod',
    summary:
      'A warm-season pulse often grown where humidity is high and rainfall is dependable.',
    palette: { sky: '#EEF2EA', mist: '#D9E2D2', soil: '#C6A56A', leaf: '#243828', accent: '#3A4038', detail: '#8A9084' },
  },
  {
    id: 'lentil',
    name: 'Lentil',
    binomial: 'Lens culinaris',
    family: 'Pulse',
    aliases: ['lentil', 'lentils', 'masoor'],
    motif: 'pod',
    summary:
      'A cool-season pulse that can perform on modest fertility and a limited supply of rain.',
    palette: { sky: '#F6F1E8', mist: '#E8DCC8', soil: '#C6A56A', leaf: '#4A6741', accent: '#C48A4A', detail: '#E4C29A' },
  },
  {
    id: 'pomegranate',
    name: 'Pomegranate',
    binomial: 'Punica granatum',
    family: 'Fruit',
    aliases: ['pomegranate', 'pomegranates'],
    motif: 'orchard',
    summary:
      'A fruit shrub for warm, relatively dry air and soils that are not left saturated.',
    palette: { sky: '#F8EEEA', mist: '#F0D8D2', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#A33B46', detail: '#E7A0A4' },
  },
  {
    id: 'banana',
    name: 'Banana',
    binomial: 'Musa spp.',
    family: 'Fruit',
    aliases: ['banana', 'bananas'],
    motif: 'palm',
    summary:
      'A tropical crop that wants heat, high humidity, plenty of potassium, and frequent moisture.',
    palette: { sky: '#E7F6EC', mist: '#D4EEDC', soil: '#C6A56A', leaf: '#1B4332', accent: '#E6C15A', detail: '#F4E09A' },
  },
  {
    id: 'mango',
    name: 'Mango',
    binomial: 'Mangifera indica',
    family: 'Fruit',
    aliases: ['mango', 'mangoes', 'mangos'],
    motif: 'orchard',
    summary:
      'A tropical tree suited to a warm season and a distinct period of rainfall.',
    palette: { sky: '#F7F3E4', mist: '#EFE4C4', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#E09A2E', detail: '#F3C96A' },
  },
  {
    id: 'grapes',
    name: 'Grapes',
    binomial: 'Vitis vinifera',
    family: 'Fruit',
    aliases: ['grapes', 'grape'],
    motif: 'vine',
    summary:
      'A perennial vine that prefers warm days, moderate humidity, and moisture that can be controlled.',
    palette: { sky: '#F3EEF6', mist: '#E4D8EE', soil: '#C6A56A', leaf: '#3D5C40', accent: '#6B3A6A', detail: '#C4A0C8' },
  },
  {
    id: 'watermelon',
    name: 'Watermelon',
    binomial: 'Citrullus lanatus',
    family: 'Fruit',
    aliases: ['watermelon', 'watermelons'],
    motif: 'vine',
    summary:
      'A heat-loving fruit with a high demand for potassium and a well-timed supply of water.',
    palette: { sky: '#E8F6EE', mist: '#D4EEDC', soil: '#C6A56A', leaf: '#1B4332', accent: '#2F6B45', detail: '#E7F0E4' },
  },
  {
    id: 'muskmelon',
    name: 'Muskmelon',
    binomial: 'Cucumis melo',
    family: 'Fruit',
    aliases: ['muskmelon', 'muskmelons', 'cantaloupe'],
    motif: 'vine',
    summary:
      'A warm-season melon that needs heat, soil that drains, and humidity that is not constantly high.',
    palette: { sky: '#F7F3E6', mist: '#EFE4C8', soil: '#C6A56A', leaf: '#4A6B32', accent: '#E0B15A', detail: '#F4D9A0' },
  },
  {
    id: 'apple',
    name: 'Apple',
    binomial: 'Malus domestica',
    family: 'Fruit',
    aliases: ['apple', 'apples'],
    motif: 'orchard',
    summary:
      'A temperate fruit that needs a cooler season and soil that stays evenly moist without waterlogging.',
    palette: { sky: '#F7F1EC', mist: '#EFE0D6', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#A33B32', detail: '#E7B2A4' },
  },
  {
    id: 'orange',
    name: 'Orange',
    binomial: 'Citrus sinensis',
    family: 'Fruit',
    aliases: ['orange', 'oranges'],
    motif: 'orchard',
    summary:
      'A citrus crop for warm subtropical conditions and slightly acidic, well-drained soil.',
    palette: { sky: '#F8F3E6', mist: '#F0E4C4', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#E08A2C', detail: '#F3C48A' },
  },
  {
    id: 'papaya',
    name: 'Papaya',
    binomial: 'Carica papaya',
    family: 'Fruit',
    aliases: ['papaya', 'papayas', 'pawpaw'],
    motif: 'palm',
    summary:
      'A fast-growing tropical fruit that needs warmth, humidity, and soil with adequate potassium.',
    palette: { sky: '#F8F1E8', mist: '#F0E0CC', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#E07A32', detail: '#F3B88A' },
  },
  {
    id: 'coconut',
    name: 'Coconut',
    binomial: 'Cocos nucifera',
    family: 'Fruit',
    aliases: ['coconut', 'coconuts'],
    motif: 'palm',
    summary:
      'A coastal palm that thrives in heat, high humidity, and abundant rainfall.',
    palette: { sky: '#E7F4F2', mist: '#D4EBE6', soil: '#C6A56A', leaf: '#1B4332', accent: '#8C6A45', detail: '#E4D2B0' },
  },
  {
    id: 'cotton',
    name: 'Cotton',
    binomial: 'Gossypium hirsutum',
    family: 'Fiber',
    aliases: ['cotton'],
    motif: 'boll',
    summary:
      'A fiber crop for a long warm season, moderate rainfall, and soil with enough potassium.',
    palette: { sky: '#F4F7F3', mist: '#E4EEE6', soil: '#C6A56A', leaf: '#2D6A4F', accent: '#F7F4EC', detail: '#D7E2D6' },
  },
  {
    id: 'jute',
    name: 'Jute',
    binomial: 'Corchorus spp.',
    family: 'Fiber',
    aliases: ['jute'],
    motif: 'grain',
    summary:
      'A fiber crop associated with hot, humid weather and substantial rainfall.',
    palette: { sky: '#F4F1E4', mist: '#E7E0C4', soil: '#C6A56A', leaf: '#6A6232', accent: '#C4A15A', detail: '#E6D09A' },
  },
  {
    id: 'coffee',
    name: 'Coffee',
    binomial: 'Coffea arabica',
    family: 'Beverage',
    aliases: ['coffee'],
    motif: 'shrub',
    summary:
      'A shrub that prefers mild temperatures, acidic soil, and rainfall spread through the year.',
    palette: { sky: '#F3EFE8', mist: '#E6DDD0', soil: '#C6A56A', leaf: '#243828', accent: '#8C3A32', detail: '#E4B2A4' },
  },
]

export const CROP_COUNT = CROPS.length

export function findCropProfile(name) {
  const key = String(name || '')
    .toLowerCase()
    .replace(/[^a-z0-9]/g, '')
  if (!key) return null
  return CROPS.find((crop) => crop.id === key || crop.aliases.includes(key)) || null
}

export const GENERIC_PALETTE = {
  sky: '#E7F3EC',
  mist: '#D5EBDD',
  soil: '#C6A56A',
  leaf: '#1B4332',
  accent: '#95D5B2',
  detail: '#D8F3DC',
}
