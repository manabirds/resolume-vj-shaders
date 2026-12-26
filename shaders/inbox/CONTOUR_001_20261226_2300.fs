/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Intricate topographic elevation rings map out a fictitious three-dimensional subterranean terrain using razor-thin bright lines.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLevels",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 3; i++) {
    v += a * noise(p);
    p *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * uScale + tCircle * 0.2;
  float h = fbm(p);

  float contour = abs(fract(h * uLevels - tCircle.x * 0.5) - 0.5) / max(fwidth(h * uLevels), 0.0001);
  float line = smoothstep(0.15, 0.0, contour);

  vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.8, 0.2), h) * line;
  col *= (1.0 + uAudioMid * 1.5);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
