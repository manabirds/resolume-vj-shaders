/*{
  "ISFVSN": "2.0",
  "TYPE": "FMT_SOURCE",
  "DESCRIPTION": "Undulating northern lights aurora curtains fill the full frame with dynamic anisotropic FBM patterns and shimmering vertical light ribbons.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uHeight",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.7
    },
    {
      "NAME": "uIntensity",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 p = vec2(uv.x * uScale, uv.y * 0.2 + t * 0.2);
  float n = fbm(p + vec2(sin(t * 0.5), cos(t * 0.3)));
  
  float curtainEdge = uHeight + sin(uv.x * 3.0 + t) * 0.1 + (n - 0.5) * 0.3;
  float dist = uv.y - curtainEdge;
  
  float glow = smoothstep(0.4, 0.0, abs(dist)) * (1.0 - smoothstep(0.0, 0.6, max(0.0, dist)));
  glow *= (0.5 + 0.5 * sin(uv.x * 6.0 + t * 2.0 + n * 4.0));
  
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
  glow *= (1.0 + audioBoost);
  
  vec3 col = 0.5 + 0.5 * cos(6.28318 * (vec3(0.3, 0.7, 0.5) + n * 0.3 + vec3(0.0, 0.33, 0.67)));
  col *= glow * uIntensity;
  col = col / (col + vec3(1.0));
  
  gl_FragColor = vec4(col, 1.0);
}
