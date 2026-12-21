/* Aether Studio read-only snapshot of foundations/tokens.json */
/* Snapshot version: 0.1.0 (Aether Mist). Embedded as a classic script so file:// needs no fetch. */
window.AETHER_STUDIO_TOKENS = {
  "name": "Aether Mist",
  "version": "0.1.0",
  "units": {
    "length": "logical",
    "time": "ms",
    "color": "sRGB",
    "opacity": "0..1"
  },
  "defaults": {
    "theme": "light",
    "density": "comfortable",
    "transparency": "mica",
    "surface": "frosted",
    "material": "frosted",
    "radius": "default",
    "palette": "default"
  },
  "themes": {
    "light": {
      "color": {
        "bg": "#f8fbfd",
        "surface": "#ffffff",
        "text": "#202b3b",
        "dataBlue": "#245f91",
        "dataRose": "#98425e",
        "dataTeal": "#1e6a62",
        "dataSlate": "#53506f",
        "muted": "#334256",
        "border": "#dce6ef",
        "line": "#43556a",
        "primary": "#20577f",
        "onPrimary": "#ffffff",
        "soft": "#edf5fa",
        "accent": "#77324e",
        "success": "#07553d",
        "successSoft": "#eaf6f0",
        "warning": "#693900",
        "warningSoft": "#fff4df",
        "danger": "#891939",
        "dangerSoft": "#fff0f2",
        "onDanger": "#ffffff",
        "mist": "#cbe7f5",
        "iris": "#e5dff0",
        "peach": "#f3d5de",
        "mint": "#d6eaf2"
      },
      "highlight": {
        "color": "#ffffff",
        "opacity": 0.18
      },
      "fillOpacity": {
        "solid": 1,
        "soft": 0.94,
        "frosted": 0.78,
        "glass": 0.68
      },
      "shadow": [
        {
          "x": 1,
          "y": 3,
          "blur": 8,
          "spread": 0,
          "color": "#272c5f",
          "opacity": 0.04
        },
        {
          "x": 4,
          "y": 12,
          "blur": 32,
          "spread": -8,
          "color": "#272c5f",
          "opacity": 0.09
        }
      ],
      "shadowFloat": [
        {
          "x": 2,
          "y": 5,
          "blur": 14,
          "spread": 0,
          "color": "#272c5f",
          "opacity": 0.06
        },
        {
          "x": 6,
          "y": 20,
          "blur": 56,
          "spread": -10,
          "color": "#272c5f",
          "opacity": 0.15
        }
      ]
    },
    "dark": {
      "color": {
        "bg": "#0d1219",
        "surface": "#151d27",
        "text": "#edf3f8",
        "dataBlue": "#a7d2fa",
        "dataRose": "#f0afc7",
        "dataTeal": "#96d9ca",
        "dataSlate": "#c5c2e5",
        "muted": "#dce7f1",
        "border": "#354452",
        "line": "#c1d5e7",
        "primary": "#b3daff",
        "onPrimary": "#091b2a",
        "soft": "#1d2b37",
        "accent": "#ffcfdd",
        "success": "#83d8b6",
        "successSoft": "#18372e",
        "warning": "#f2c77f",
        "warningSoft": "#3c3020",
        "danger": "#ffa9b7",
        "dangerSoft": "#40232b",
        "onDanger": "#34151c",
        "mist": "#28536c",
        "iris": "#393746",
        "peach": "#563341",
        "mint": "#273f51"
      },
      "highlight": {
        "color": "#e6eaff",
        "opacity": 0.04
      },
      "fillOpacity": {
        "solid": 1,
        "soft": 0.94,
        "frosted": 0.84,
        "glass": 0.76
      },
      "shadow": [
        {
          "x": 1,
          "y": 3,
          "blur": 8,
          "spread": 0,
          "color": "#040618",
          "opacity": 0.12
        },
        {
          "x": 4,
          "y": 12,
          "blur": 32,
          "spread": -8,
          "color": "#040618",
          "opacity": 0.22
        }
      ],
      "shadowFloat": [
        {
          "x": 2,
          "y": 5,
          "blur": 14,
          "spread": 0,
          "color": "#040618",
          "opacity": 0.18
        },
        {
          "x": 6,
          "y": 20,
          "blur": 56,
          "spread": -10,
          "color": "#040618",
          "opacity": 0.38
        }
      ]
    }
  },
  "materials": {
    "solid": {
      "colorRole": "surface",
      "blur": 0
    },
    "soft": {
      "colorRole": "soft",
      "blur": 8
    },
    "frosted": {
      "colorRole": "surface",
      "blur": 20
    },
    "glass": {
      "colorRole": "surface",
      "blur": 28
    }
  },
  "lighting": {
    "source": "topLeft",
    "direction": "bottomRight",
    "edgeBlur": 0,
    "highlightEnd": 0.56
  },
  "ambient": {
    "colorRoles": [
      "mist",
      "peach"
    ],
    "blurReference": 48,
    "tintPairs": {
      "mist": "peach",
      "iris": "iris",
      "peach": "peach",
      "mint": "mint"
    },
    "tintOpacity": {
      "start": 0.12,
      "middle": 0.05,
      "end": 0.14
    }
  },
  "controlGlass": {
    "actionOpacity": 0.84,
    "statusOpacity": {
      "light": 0.86,
      "dark": 0.86
    },
    "trackOpacity": {
      "light": 0.84,
      "dark": 0.84
    },
    "light": {
      "actionInk": "#042a53",
      "dangerInk": "#891939",
      "trackInk": "#111b33"
    },
    "dark": {
      "actionInk": "#d3edff",
      "dangerInk": "#ffa9b7",
      "trackInk": "#f2f5ff"
    }
  },
  "transparencyLevels": {
    "attribute": "data-ae-transparency",
    "default": "mica",
    "levels": {
      "mica": {
        "label": {
          "zh": "默认 · 云母",
          "en": "Mica · Default"
        },
        "fillOpacity": {
          "light": {
            "soft": 0.94,
            "frosted": 0.78,
            "glass": 0.68
          },
          "dark": {
            "soft": 0.94,
            "frosted": 0.84,
            "glass": 0.76
          }
        },
        "stateOpacity": {
          "light": {
            "action": 0.84,
            "status": 0.86,
            "track": 0.84,
            "tableHead": 0.76,
            "tableRow": 0.72,
            "tableHover": 0.12,
            "tabHover": 0.84
          },
          "dark": {
            "action": 0.88,
            "status": 0.86,
            "track": 0.84,
            "tableHead": 0.82,
            "tableRow": 0.76,
            "tableHover": 0.14,
            "tabHover": 0.88
          }
        },
        "washOpacity": {
          "start": 0.12,
          "middle": 0.05,
          "end": 0.14
        },
        "dialogBackdropOpacity": 0.42
      },
      "frosted": {
        "label": {
          "zh": "半透明磨砂",
          "en": "Frosted"
        },
        "fillOpacity": {
          "light": {
            "soft": 0.9,
            "frosted": 0.52,
            "glass": 0.42
          },
          "dark": {
            "soft": 0.92,
            "frosted": 0.62,
            "glass": 0.54
          }
        },
        "stateOpacity": {
          "light": {
            "action": 0.65,
            "status": 0.64,
            "track": 0.62,
            "tableHead": 0.58,
            "tableRow": 0.48,
            "tableHover": 0.08,
            "tabHover": 0.64
          },
          "dark": {
            "action": 0.72,
            "status": 0.7,
            "track": 0.66,
            "tableHead": 0.64,
            "tableRow": 0.56,
            "tableHover": 0.1,
            "tabHover": 0.72
          }
        },
        "washOpacity": {
          "start": 0.1,
          "middle": 0.04,
          "end": 0.12
        },
        "dialogBackdropOpacity": 0.34
      },
      "ultra": {
        "label": {
          "zh": "超高透明磨砂",
          "en": "Ultra-clear frosted"
        },
        "fillOpacity": {
          "light": {
            "soft": 0.82,
            "frosted": 0.28,
            "glass": 0.2
          },
          "dark": {
            "soft": 0.86,
            "frosted": 0.38,
            "glass": 0.3
          }
        },
        "stateOpacity": {
          "light": {
            "action": 0.4,
            "status": 0.38,
            "track": 0.36,
            "tableHead": 0.36,
            "tableRow": 0.28,
            "tableHover": 0.06,
            "tabHover": 0.38
          },
          "dark": {
            "action": 0.46,
            "status": 0.44,
            "track": 0.42,
            "tableHead": 0.42,
            "tableRow": 0.34,
            "tableHover": 0.07,
            "tabHover": 0.44
          }
        },
        "washOpacity": {
          "start": 0.08,
          "middle": 0.03,
          "end": 0.1
        },
        "dialogBackdropOpacity": 0.26
      }
    },
    "overrideAttribute": "data-ae-transparency",
    "overrideValues": [
      "mica",
      "frosted",
      "ultra"
    ]
  },
  "surfaceModes": {
    "attribute": "data-ae-surface",
    "element": "html",
    "default": "frosted",
    "values": [
      "solid",
      "mica",
      "frosted",
      "ultra"
    ],
    "modes": {
      "solid": {
        "label": {
          "zh": "纯色",
          "en": "Solid"
        },
        "opacity": {
          "light": 1,
          "dark": 1
        },
        "blur": 0,
        "controlOpacity": {
          "action": 1,
          "status": 1
        }
      },
      "mica": {
        "label": {
          "zh": "云母",
          "en": "Mica"
        },
        "opacity": {
          "light": 0.84,
          "dark": 0.88
        },
        "blur": 10,
        "controlOpacity": {
          "action": 0.92,
          "status": 0.92
        }
      },
      "frosted": {
        "label": {
          "zh": "磨砂玻璃",
          "en": "Frosted glass"
        },
        "opacity": {
          "light": 0.4,
          "dark": 0.52
        },
        "blur": 20,
        "controlOpacity": {
          "action": 0.86,
          "status": 0.86
        }
      },
      "ultra": {
        "label": {
          "zh": "高透玻璃",
          "en": "Ultra-clear glass"
        },
        "opacity": {
          "light": 0.18,
          "dark": 0.3
        },
        "blur": 28,
        "controlOpacity": {
          "action": 0.82,
          "status": 0.82
        }
      }
    },
    "semanticPaint": "Primary/danger buttons and status surfaces keep their palette semantic fill color; controlOpacity sets the minimum translucent fill for legibility.",
    "transparencyProfile": "composes with transparencyLevels; solid uses an opaque fill",
    "overrideAttribute": "data-ae-surface",
    "localOverridePriority": true,
    "nestedLayers": {
      "maxDepth": 3,
      "algorithm": "each nested surface mixes its parent paint with the depth tint; opacity lifts by the mode step and caps at 1",
      "opacityStep": {
        "solid": 0,
        "mica": 0.06,
        "frosted": 0.08,
        "ultra": 0.06
      },
      "levels": [
        {
          "depth": 1,
          "tint": "mist",
          "mix": 0.12
        },
        {
          "depth": 2,
          "tint": "iris",
          "mix": 0.18
        },
        {
          "depth": 3,
          "tint": "peach",
          "mix": 0.22
        }
      ],
      "explicitOverride": "data-ae-surface"
    },
    "reducedFallback": {
      "attribute": "data-ae-transparency",
      "value": "reduced",
      "result": "solid",
      "priority": "accessibility"
    },
    "refraction": "separate axis; not controlled by surface mode"
  },
  "reducedTransparency": {
    "attributeValue": "reduced",
    "blur": 0,
    "fillOpacity": 1,
    "priority": "accessibility"
  },
  "radius": {
    "sm": 8,
    "md": 12,
    "lg": 16,
    "xl": 24
  },
  "radiusModes": {
    "default": "component",
    "subtle": {
      "panel": 10,
      "control": 6,
      "micro": 3
    },
    "none": 0
  },
  "spatial": {
    "enabled": false,
    "perspective": 1200,
    "poseDegrees": {
      "sidebar": {
        "rotateY": 18
      },
      "card": {
        "rotateX": 6,
        "rotateY": -11
      },
      "dock": {
        "rotateX": 20
      }
    },
    "depth": {
      "near": 16,
      "far": 4
    },
    "breathe": {
      "enabled": false,
      "lift": 3,
      "period": 6000
    }
  },
  "spacing": [
    4,
    8,
    12,
    16,
    24,
    32,
    48
  ],
  "density": {
    "compact": {
      "controlHeight": 36,
      "cardPadding": 16
    },
    "comfortable": {
      "controlHeight": 40,
      "cardPadding": 24
    },
    "spacious": {
      "controlHeight": 44,
      "cardPadding": 32
    }
  },
  "typography": {
    "font": [
      "system-ui",
      "-apple-system",
      "Segoe UI",
      "PingFang SC",
      "Microsoft YaHei",
      "sans-serif"
    ],
    "roles": {
      "display": {
        "size": 40,
        "lineHeight": 52,
        "weight": 700
      },
      "pageTitle": {
        "size": 28,
        "lineHeight": 38,
        "weight": 650
      },
      "sectionTitle": {
        "size": 20,
        "lineHeight": 28,
        "weight": 650
      },
      "body": {
        "size": 16,
        "lineHeight": 26,
        "weight": 400
      },
      "control": {
        "size": 14,
        "lineHeight": 20,
        "weight": 500
      },
      "caption": {
        "size": 12,
        "lineHeight": 18,
        "weight": 400
      }
    }
  },
  "motion": {
    "fast": 140,
    "slow": 220,
    "reduced": 0,
    "ease": [
      0.2,
      0.8,
      0.2,
      1
    ],
    "press": {
      "scale": 0.98,
      "duration": 80,
      "releaseEase": [
        0.22,
        1.4,
        0.42,
        1
      ]
    },
    "dynamic": {
      "enter": 220,
      "exit": 140,
      "enterEase": [
        0.2,
        0.8,
        0.2,
        1
      ],
      "exitEase": [
        0.4,
        0,
        1,
        1
      ],
      "rise": 8,
      "scale": 0.96
    }
  },
  "paletteApi": {
    "attribute": "data-ae-palette",
    "element": "html",
    "values": [
      "default",
      "ice",
      "blush",
      "twilight",
      "midnight"
    ],
    "default": "default",
    "unknownValue": "default",
    "themeAttribute": "data-ae-theme",
    "themes": [
      "light",
      "dark"
    ],
    "themePaletteIndependent": true,
    "stylesheet": "aether-palettes.css",
    "loadAfter": [
      "aether-tokens.css",
      "aether.css"
    ],
    "dataColorTokens": [
      "dataBlue",
      "dataRose",
      "dataTeal",
      "dataSlate"
    ]
  },
  "palettes": {
    "default": {
      "label": "蓝白粉",
      "light": {
        "bg": "#f8fbfd",
        "surface": "#ffffff",
        "text": "#202b3b",
        "muted": "#334256",
        "border": "#dce6ef",
        "line": "#43556a",
        "primary": "#20577f",
        "onPrimary": "#ffffff",
        "soft": "#edf5fa",
        "accent": "#77324e",
        "success": "#07553d",
        "successSoft": "#eaf6f0",
        "warning": "#693900",
        "warningSoft": "#fff4df",
        "danger": "#891939",
        "dangerSoft": "#fff0f2",
        "onDanger": "#ffffff",
        "mist": "#cbe7f5",
        "iris": "#e5dff0",
        "peach": "#f3d5de",
        "mint": "#d6eaf2",
        "actionTint": "#042a53",
        "dataBlue": "#245f91",
        "dataRose": "#98425e",
        "dataTeal": "#1e6a62",
        "dataSlate": "#53506f"
      },
      "dark": {
        "bg": "#0d1219",
        "surface": "#151d27",
        "text": "#edf3f8",
        "muted": "#dce7f1",
        "border": "#354452",
        "line": "#c1d5e7",
        "primary": "#b3daff",
        "onPrimary": "#091b2a",
        "soft": "#1d2b37",
        "accent": "#ffcfdd",
        "success": "#83d8b6",
        "successSoft": "#18372e",
        "warning": "#f2c77f",
        "warningSoft": "#3c3020",
        "danger": "#ffa9b7",
        "dangerSoft": "#40232b",
        "onDanger": "#34151c",
        "mist": "#28536c",
        "iris": "#393746",
        "peach": "#563341",
        "mint": "#273f51",
        "actionTint": "#d3edff",
        "dataBlue": "#a7d2fa",
        "dataRose": "#f0afc7",
        "dataTeal": "#96d9ca",
        "dataSlate": "#c5c2e5"
      }
    },
    "ice": {
      "label": "冰雾蓝",
      "light": {
        "bg": "#f7fbfd",
        "surface": "#ffffff",
        "text": "#202b3b",
        "muted": "#334256",
        "border": "#dce6ef",
        "line": "#43556a",
        "primary": "#145970",
        "onPrimary": "#ffffff",
        "soft": "#eaf4f9",
        "accent": "#114b62",
        "success": "#07553d",
        "successSoft": "#eaf6f0",
        "warning": "#693900",
        "warningSoft": "#fff4df",
        "danger": "#891939",
        "dangerSoft": "#fff0f2",
        "onDanger": "#ffffff",
        "mist": "#c5e7f5",
        "iris": "#dce7f0",
        "peach": "#ecdde2",
        "mint": "#d6eaf2",
        "actionTint": "#002f43",
        "dataBlue": "#195c78",
        "dataRose": "#98536a",
        "dataTeal": "#276b71",
        "dataSlate": "#4c5e70"
      },
      "dark": {
        "bg": "#0c131a",
        "surface": "#151d27",
        "text": "#edf3f8",
        "muted": "#dce7f1",
        "border": "#354452",
        "line": "#c1d5e7",
        "primary": "#a4e0f6",
        "onPrimary": "#091b2a",
        "soft": "#1a2c37",
        "accent": "#b8edff",
        "success": "#83d8b6",
        "successSoft": "#18372e",
        "warning": "#f2c77f",
        "warningSoft": "#3c3020",
        "danger": "#ffa9b7",
        "dangerSoft": "#40232b",
        "onDanger": "#34151c",
        "mist": "#24566f",
        "iris": "#303d48",
        "peach": "#46343a",
        "mint": "#273f51",
        "actionTint": "#cff7ff",
        "dataBlue": "#a6e3f4",
        "dataRose": "#f1b9cd",
        "dataTeal": "#98ddd5",
        "dataSlate": "#bfd0df"
      }
    },
    "blush": {
      "label": "粉紫雾",
      "light": {
        "bg": "#fcf9fb",
        "surface": "#ffffff",
        "text": "#202b3b",
        "muted": "#334256",
        "border": "#dce6ef",
        "line": "#43556a",
        "primary": "#843859",
        "onPrimary": "#ffffff",
        "soft": "#f7eef3",
        "accent": "#603a73",
        "success": "#07553d",
        "successSoft": "#eaf6f0",
        "warning": "#693900",
        "warningSoft": "#fff4df",
        "danger": "#891939",
        "dangerSoft": "#fff0f2",
        "onDanger": "#ffffff",
        "mist": "#d6e7f2",
        "iris": "#e8d8e5",
        "peach": "#f2d5e0",
        "mint": "#d6eaf2",
        "actionTint": "#4b0d2c",
        "dataBlue": "#3c6280",
        "dataRose": "#793c60",
        "dataTeal": "#8a574d",
        "dataSlate": "#594b71"
      },
      "dark": {
        "bg": "#151116",
        "surface": "#1d1720",
        "text": "#f6edf3",
        "muted": "#e6dbe3",
        "border": "#493847",
        "line": "#d4c0d0",
        "primary": "#fac3db",
        "onPrimary": "#32121f",
        "soft": "#30232d",
        "accent": "#e8ceff",
        "success": "#83d8b6",
        "successSoft": "#18372e",
        "warning": "#f2c77f",
        "warningSoft": "#3c3020",
        "danger": "#ffa9b7",
        "dangerSoft": "#40232b",
        "onDanger": "#34151c",
        "mist": "#314958",
        "iris": "#493747",
        "peach": "#593448",
        "mint": "#273f51",
        "actionTint": "#ffe1f0",
        "dataBlue": "#b5d9f4",
        "dataRose": "#efb5d1",
        "dataTeal": "#f0c3a1",
        "dataSlate": "#d2c0e6"
      }
    },
    "twilight": {
      "label": "红蓝暮光",
      "light": {
        "bg": "#fafafc",
        "surface": "#ffffff",
        "text": "#202b3b",
        "muted": "#334256",
        "border": "#dce6ef",
        "line": "#43556a",
        "primary": "#2b5080",
        "onPrimary": "#ffffff",
        "soft": "#eef1f7",
        "accent": "#832a35",
        "success": "#07553d",
        "successSoft": "#eaf6f0",
        "warning": "#693900",
        "warningSoft": "#fff4df",
        "danger": "#891939",
        "dangerSoft": "#fff0f2",
        "onDanger": "#ffffff",
        "mist": "#cedced",
        "iris": "#e4e0eb",
        "peach": "#f0d9dd",
        "mint": "#d6eaf2",
        "actionTint": "#14285b",
        "dataBlue": "#285789",
        "dataRose": "#994149",
        "dataTeal": "#3e6d66",
        "dataSlate": "#564d76"
      },
      "dark": {
        "bg": "#101219",
        "surface": "#171923",
        "text": "#f0f2f8",
        "muted": "#dce0ed",
        "border": "#3b4051",
        "line": "#bdc7df",
        "primary": "#b2ceff",
        "onPrimary": "#102036",
        "soft": "#242b39",
        "accent": "#ffcbc7",
        "success": "#83d8b6",
        "successSoft": "#18372e",
        "warning": "#f2c77f",
        "warningSoft": "#3c3020",
        "danger": "#ffa9b7",
        "dangerSoft": "#40232b",
        "onDanger": "#34151c",
        "mist": "#354b67",
        "iris": "#383744",
        "peach": "#56313c",
        "mint": "#273f51",
        "actionTint": "#d9e8ff",
        "dataBlue": "#adcbf3",
        "dataRose": "#ffc2bc",
        "dataTeal": "#9fe0d3",
        "dataSlate": "#d0c8ee"
      }
    },
    "midnight": {
      "label": "深夜蓝粉",
      "light": {
        "bg": "#f7f9fc",
        "surface": "#ffffff",
        "text": "#202b3b",
        "muted": "#334256",
        "border": "#dce6ef",
        "line": "#43556a",
        "primary": "#214569",
        "onPrimary": "#ffffff",
        "soft": "#ecf1f6",
        "accent": "#743049",
        "success": "#07553d",
        "successSoft": "#eaf6f0",
        "warning": "#693900",
        "warningSoft": "#fff4df",
        "danger": "#891939",
        "dangerSoft": "#fff0f2",
        "onDanger": "#ffffff",
        "mist": "#cfdfed",
        "iris": "#dfdde8",
        "peach": "#f0d6df",
        "mint": "#d6eaf2",
        "actionTint": "#0c2240",
        "dataBlue": "#294e78",
        "dataRose": "#934259",
        "dataTeal": "#286b66",
        "dataSlate": "#56516c"
      },
      "dark": {
        "bg": "#090d13",
        "surface": "#121820",
        "text": "#f0f3f8",
        "muted": "#dce4ed",
        "border": "#333e4a",
        "line": "#bdcad8",
        "primary": "#ffbcd5",
        "onPrimary": "#2a1320",
        "soft": "#182530",
        "accent": "#bbdfff",
        "success": "#83d8b6",
        "successSoft": "#18372e",
        "warning": "#f2c77f",
        "warningSoft": "#3c3020",
        "danger": "#ffa9b7",
        "dangerSoft": "#40232b",
        "onDanger": "#34151c",
        "mist": "#23465f",
        "iris": "#302f3b",
        "peach": "#4d2c39",
        "mint": "#273f51",
        "actionTint": "#ffe0ec",
        "dataBlue": "#b5d9f4",
        "dataRose": "#f4bad2",
        "dataTeal": "#9fdfcf",
        "dataSlate": "#d0c4e8"
      }
    }
  },
  "shadowDirectional": {
    "light": {
      "x": 2,
      "y": 6,
      "blur": 16,
      "spread": -8,
      "color": "#2a4870",
      "opacity": 0.22
    },
    "dark": {
      "x": 2,
      "y": 6,
      "blur": 16,
      "spread": -8,
      "color": "#030c19",
      "opacity": 0.42
    }
  }
};
