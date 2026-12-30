/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Linked stereographic great circles weave a luminous hovering torus halo in four-dimensional precession while preserving an untouched pitch-black central safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bass = shapedFft(audioBass * uAudioGain, TIME, 1.2);
  float med = shapedFft(audioMed * uAudioGain, TIME, 2.5);
  float high = shapedFft(audioHigh * uAudioGain, TIME, 4.0);
  vec2 p = uv / uScale;
  vec3 col = vec3(0.0);
  for (int i = 0; i < 16; i++) {
    float fi = float(i);
    float theta = fi * (6.2831853 / 16.0) + t * (1.0 + 0.2 * med);
    float phi = 0.55 + 0.2 * sin(theta * 2.0 + t) + 0.1 * bass;
    vec4 q = vec4(cos(phi) * cos(theta), cos(phi) * sin(theta), sin(phi) * cos(t * 0.5), sin(phi) * sin(t * 0.5));
    vec2 center = vec2(q.x, q.y) / (1.0 + q.w * 0.35) * (uCenterGap + 0.35);
    float radius = 0.22 + 0.08 * cos(fi + t);
    float dist = abs(length(p - center) - radius);
    float aa = max(fwidth(dist), 0.001);
    float wire = smoothstep(aa * 1.5, 0.0, dist);
    float halo = exp(-dist * 18.0) * uGlow;
    vec3 ringCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + fi * 0.38 + high * 2.0);
    col += ringCol * (wire * 1.5 + halo);
  }
  col *= smoothstep(uCenterGap, uCenterGap + 0.08, r);
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
