/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A symmetrical procedural PCB circuit trace network flashes with synchronized logic pulses across orthogonal copper paths. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float low = shapedFft(audioBass, TIME, 1.0) * uAudioLow;
  vec2 p = abs(uv) * uScale;
  float trace = abs(sin(p.x * 3.14159) * cos(p.y * 3.14159));
  float edge = fwidth(trace);
  float line = smoothstep(0.05, 0.05 + edge * 2.0, trace);
  float packet = pow(fract(trace * uPacketRate - t * 2.0), 4.0) * (1.0 + low);
  vec3 col = vec3(0.0, 0.9, 0.7) * (1.0 - line) * uGlow + vec3(1.0) * packet;
  col = col / (1.0 + col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * uAlphaMode;
  gl_FragColor = vec4(col, alpha);
}
