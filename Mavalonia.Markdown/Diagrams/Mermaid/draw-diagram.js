import './engine-globals.js' // Before Mermaid, which may use them as it's loaded.
import { mermaid } from './mermaid.js'

let initializedTheme

const initialize = (theme, { fontFamily, maxDescriptionLength, maxSvgLength, measurer }) => {
  if (theme === initializedTheme) return

  mermaid.initialize({
    startOnLoad: false,
    securityLevel: 'strict',
    theme,
    fontFamily,
    output: { cssVariables: false }, // Every colour as itself, rather than as a variable, which only browsers know.
    limits: { maxSourceLength: maxDescriptionLength, maxOutputLength: maxSvgLength },
    ...(measurer && { measurer: createMeasurer(measurer) }),
  })
  initializedTheme = theme
}

// Without one, Mermaid estimates the widths by tables of its own.
const createMeasurer = ({ getWidth, getAscent, getDescent }) => ({
  id: 'mavalonia',
  width: (text, { family, size, weight }, style) => getWidth(text, family, size, weight, style),
  metrics: ({ family, size, weight }) => {
    const ascent = getAscent(family, size, weight)
    const descent = getDescent(family, size, weight)
    return { ascent, descent, lineHeight: ascent + descent }
  },
})

// Returns { svg }, or { error } when the description has one, or is too large.
export const draw = async (description, theme, settings) => {
  try {
    initialize(theme, settings)
    const { svg } = await mermaid.render('diagram', description)
    return { svg }
  } catch (error) {
    return { error }
  }
}
