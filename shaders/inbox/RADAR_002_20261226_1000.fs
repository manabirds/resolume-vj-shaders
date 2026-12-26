/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A calibrated phased-array telemetry scope sweeps razor-sharp angular wedges over concentric vernier range arcs, awakening drifting target blips with fading velocity tails on pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float r = length(uv) * 2.0;
  float theta = atan(uv.y, uv.x);
  float ring = abs(fract(r * uRings - 0.5) - 0.5) / fwidth(r * uRings);
  float ringMask = 1.0 - smoothstep(0.0, 0.1, ring);
  float sweepAngle = mod(theta - t, 6.2831853);
  float sweep = exp(-uSweepFade * sweepAngle);
  vec3 col = vec3(0.0, 0.9, 0.6) * ringMask * 0.5;
  col += vec3(0.2, 1.0, 0.8) * sweep;
  float high = shapedFft(uAudioHigh, TIME, 3.0);
  for (int i = 0; i < 8; i++) {
    if (float(i) >= uBlipCount) continue;
    float seed = float(i) + 1.0;
    vec2 blipPos = vec2(sin(seed * 2.4 + t * 0.2), cos(seed * 1.7 - t * 0.3)) * 0.6;
    float d = length(uv - blipPos);
    float blip = smoothstep(0.03, 0.0, d) * (1.0 + high * 2.0);
    col += vec3(1.0, 1.0, 1.0) * blip;
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
