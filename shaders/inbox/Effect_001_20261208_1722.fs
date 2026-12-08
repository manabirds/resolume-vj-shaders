/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Stylize",
    "Glitch",
    "Filter"
  ],
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "kaleidoSegments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "chromaSplit",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.0,
      "MAX": 0.1
    },
    {
      "NAME": "zoomAmount",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/

const float PI = 3.14159265359;

vec2 rotate(vec2 uv, float angle) {
    float c = cos(angle);
    float s = sin(angle);
    return mat2(c, -s, s, c) * uv;
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    if (RENDERSIZE.x > RENDERSIZE.y) {
        p.x *= RENDERSIZE.x / RENDERSIZE.y;
    } else {
        p.y *= RENDERSIZE.y / RENDERSIZE.x;
    }
    
    float t = TIME * speed * 0.5;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 2.0 * PI), 4.0);
    float audioReact = audioBass * 0.3 + audioMed * 0.2;
    
    // Kaleidoscopic fold
    float angle = atan(p.y, p.x);
    float radius = length(p);
    float seg = max(1.0, kaleidoSegments);
    float aMod = (2.0 * PI) / seg;
    angle = mod(angle, aMod);
    angle = abs(angle - aMod * 0.5);
    
    vec2 kluv = vec2(cos(angle), sin(angle)) * radius;
    
    // Audio & BPM warp
    float zoom = 1.0 - (zoomAmount + audioReact * 0.2 + beatPulse * 0.1);
    kluv *= zoom;
    
    // Glitch scanline offset
    float scanLine = step(0.9, fract(uv.y * 20.0 + t * 5.0)) * glitchIntensity;
    kluv.x += (sin(t * 20.0 + uv.y * 50.0) * 0.02) * scanLine;
    
    // Chromatic aberration
    vec2 dir = normalize(p + 0.001);
    float split = chromaSplit * (1.0 + audioHigh * 2.0 + beatPulse);
    
    vec2 uvR = clamp(kluv + 0.5 + dir * split, 0.0, 1.0);
    vec2 uvG = clamp(kluv + 0.5, 0.0, 1.0);
    vec2 uvB = clamp(kluv + 0.5 - dir * split, 0.0, 1.0);
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, uvR);
    vec4 colG = IMG_NORM_PIXEL(inputImage, uvG);
    vec4 colB = IMG_NORM_PIXEL(inputImage, uvB);
    
    vec4 col = vec4(colR.r, colG.g, colB.b, 1.0);
    
    // Tint with primary color & hue shift
    vec3 tint = primaryColor.rgb;
    col.rgb = mix(col.rgb, col.rgb * tint * 1.5, 0.3);
    
    // Output final color with full alpha for FF_EFFECT
    gl_FragColor = vec4(col.rgb, 1.0);
}