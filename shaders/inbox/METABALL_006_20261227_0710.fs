/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid-chrome metaballs with hyperbolic geodesic folding, analytical potential gradient normals, Cosine Palette studio reflections, and neon rim lighting",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;
const int MAX_BLOBS = 10;

vec3 cosineStudioPalette(float t) {
  vec3 a = vec3(0.42, 0.48, 0.58);
  vec3 b = vec3(0.48, 0.45, 0.42);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.55, 0.72, 0.92);
  return a + b * cos(TAU * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float loop8 = TIME * (TAU / 8.0);
  float phase = loop8 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);

  float r2 = max(dot(uv, uv), 0.08);
  vec2 p = mix(uv, uv / (r2 + 0.72), 0.22);
  float arcDisp = 0.03 * sin(atan(p.y, p.x) * 5.0 + length(p) * 4.0 - phase);
  p += normalize(p + vec2(0.0001)) * arcDisp;

  float phi = 0.0;
  vec2 grad = vec2(0.0);
  float eps = 0.008;

  for (int i = 0; i < MAX_BLOBS; i++) {
    if (float(i) < uBlobCount + 0.5) {
      float fi = float(i);
      float orbitPhase = phase + fi * 1.13;
      vec2 center = vec2(
        0.44 * sin(orbitPhase * (1.0 + mod(fi, 2.0)) + fi * 0.7),
        0.38 * cos(orbitPhase * (1.0 + mod(fi + 1.0, 2.0)) - fi * 0.9)
      );
      float radius = (0.12 + 0.04 * sin(fi * 2.1 + phase)) * (1.0 + bass * 0.35);
      float rSq = radius * radius;
      vec2 d = p - center;
      float denom = dot(d, d) + eps;
      phi += rSq / denom;
      grad += (-2.0 * rSq / (denom * denom)) * d;
    }
  }

  float iso = 1.0 / max(uSmoothness * 7.0, 0.35);
  float surfaceMask = smoothstep(iso - 0.18, iso + 0.12, phi);

  vec3 N = normalize(vec3(-grad * 0.18, 1.0));
  vec3 I = normalize(vec3(p * 0.45, -1.0));
  vec3 R = reflect(I, N);

  float envCoord = R.x * 0.65 + R.y * 0.45 + 0.25 * sin(R.z * 3.0);
  vec3 chrome = cosineStudioPalette(envCoord);
  chrome = pow(clamp(chrome, 0.0, 1.0), vec3(uChromeContrast));

  float fresnel = pow(clamp(1.0 - max(dot(-I, N), 0.0), 0.0, 1.0), 3.0);
  vec3 rimTint = mix(vec3(0.08, 0.92, 1.0), vec3(0.75, 0.25, 1.0), 0.5 + 0.5 * sin(atan(N.y, N.x) + phase));

  vec3 bgField = vec3(0.02, 0.03, 0.07) + vec3(0.04, 0.16, 0.28) * clamp(phi * 0.28, 0.0, 1.0);
  float perimShimmer = smoothstep(0.45, 0.95, length(uv)) * (0.2 + bass * 0.8) * (0.5 + 0.5 * cos(atan(uv.y, uv.x) * 6.0 - phase * 2.0));

  vec3 metalCol = chrome * 1.15 + rimTint * fresnel * (1.2 + bass * 2.2);
  vec3 col = mix(bgField, metalCol, surfaceMask);
  col += rimTint * perimShimmer * 0.18;

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
