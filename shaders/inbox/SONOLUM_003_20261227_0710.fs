/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 acoustic cavitation sonoluminescence fluid chamber with collapsing pressure-wave shells, 2.5D analytical SDF bubble normals, orbiting 3D point light, Fresnel rim reflections, micro-filament plasma tendrils, and chromatic shockwave halos.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float polarNoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float polarFbm(float ang, float rad, float t) {
  float sum = 0.0;
  float amp = 0.5;
  vec2 q = vec2(cos(ang) * rad, sin(ang) * rad) * 3.5 + vec2(t * 0.6, -t * 0.4);
  const int OCT = 4;
  for (int i = 0; i < OCT; i++) {
    sum += amp * polarNoise(q);
    q = q * 2.07 + vec2(1.7, -2.3);
    amp *= 0.5;
  }
  return sum;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = mod(TIME, 8.0) / 8.0;
  float cyc = loop8 * TAU * max(floor(uSpeed * 2.0 + 0.5), 1.0) + TIME * 0.1 * uSpeed;
  float collapseWave = pow(0.5 + 0.5 * cos(cyc), 3.0);
  float flashSpike = pow(max(-cos(cyc), 0.0), 6.0) + bass * 0.9;

  vec2 p = uv / max(uScale, 0.25);
  float r = length(p);
  float ang = atan(p.y, p.x);

  float bubbleR = 0.26 + 0.12 * collapseWave - 0.09 * bass;
  float sdBubble = r - bubbleR;
  vec2 gradR = p / max(r, 1e-4);

  float shellPhase = r * uShockFreq - cyc * 2.0;
  float harmonic = sin(shellPhase) + 0.4 * med * sin(shellPhase * 2.0 + ang * 2.0);
  float rippleSlope = cos(shellPhase) * 0.35 * exp(-abs(sdBubble) * 3.0);
  vec2 slope2D = gradR * (smoothstep(0.06, 0.0, abs(sdBubble)) * 0.75 + rippleSlope);
  vec3 normal25D = normalize(vec3(-slope2D, max(sqrt(max(1.0 - dot(slope2D, slope2D), 0.04)), 0.15)));

  vec3 lightPos = vec3(0.9 * cos(loop8 * TAU), 0.85 * sin(loop8 * TAU), 1.25);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 L = normalize(lightPos - vec3(p, max(bubbleR - r, 0.0)));
  vec3 H = normalize(L + viewDir);

  float diff = max(dot(normal25D, L), 0.0);
  float spec = pow(max(dot(normal25D, H), 0.0), 48.0);
  float fresnel = pow(1.0 - max(dot(normal25D, viewDir), 0.0), 4.0);

  vec3 chamberBg = mix(vec3(0.015, 0.03, 0.075), vec3(0.004, 0.008, 0.022), smoothstep(0.0, 1.1, r));
  float fw = max(fwidth(sdBubble), 0.002);
  float wallLine = smoothstep(0.012 + fw, 0.001, abs(sdBubble));
  float pressureRing = pow(max(harmonic, 0.0), 4.0) * exp(-max(sdBubble, 0.0) * 3.2);

  float fbmVal = polarFbm(ang, r, loop8 * 8.0);
  float tendrils = pow(max(1.0 - abs(sin(ang * 7.0 + fbmVal * 6.5 - cyc)), 0.0), 6.0);
  tendrils *= exp(-r * (4.8 - 1.5 * high)) * (0.5 + 1.1 * high) * uPlasmaGain;

  float coreGlow = exp(-r * (14.0 - 4.0 * flashSpike)) * (1.1 + 1.6 * flashSpike) * uPlasmaGain;
  float haloR = exp(-abs(r - bubbleR - 0.04) * 28.0);
  float haloG = exp(-abs(r - bubbleR) * 28.0);
  float haloB = exp(-abs(r - bubbleR + 0.04) * 28.0);
  vec3 shockHalo = vec3(haloR * 0.45, haloG * 0.85, haloB * 1.25) * (0.45 + 0.55 * uGlow);

  vec3 plasmaCol = mix(vec3(0.25, 0.72, 1.0), vec3(0.95, 0.98, 1.0), clamp(coreGlow, 0.0, 1.0));
  vec3 col = chamberBg;
  col += vec3(0.08, 0.42, 0.85) * pressureRing * (0.55 + 0.4 * med);
  col += shockHalo;
  col += vec3(0.45, 0.88, 1.0) * (wallLine * 0.85 + fresnel * 0.9 + diff * 0.25 + spec * 1.35) * smoothstep(0.22, 0.0, abs(sdBubble)) * uGlow;
  col += vec3(0.55, 0.75, 1.0) * tendrils * uGlow;
  col += plasmaCol * coreGlow;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
