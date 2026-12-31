/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiple kinetic blast waves surge outward with razor-sharp chromatic aberration spikes leaving the center dark.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  float lp = mod(TIME * uSpeed, 8.0) / 8.0;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  float waveMax = floor(uWaves + 0.5);
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    if (fi < waveMax) {
      float phaseOffset = fi * 0.5;
      float wavefront = fract(lp * 1.5 - phaseOffset);
      float dist = abs(r - wavefront * 0.8);
      float jagged = sin(th * 12.0 + fi * 3.14) * uJaggedness;
      float ring = smoothstep(0.04 + jagged, 0.0, dist);
      float rCol = smoothstep(0.04, 0.0, abs(r - wavefront * 0.8 + uDispersion));
      float bCol = smoothstep(0.04, 0.0, abs(r - wavefront * 0.8 - uDispersion));
      vec3 wCol = vec3(rCol, ring, bCol) * (1.0 + audioBoost * 2.0) * (2.0 - wavefront);
      col += wCol;
    }
  },
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
