/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves weave complex geometric loops with multi-phase afterglow trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  for(int i=0; i<48; i++) {
    float phi = float(i) * 0.1309 + t;
    vec2 p = vec2(0.4 * sin(uFreqA * phi + 1.57), 0.4 * sin(uFreqB * phi));
    minDist = min(minDist, length(uv - p));
  }
  float glow = uGlow / (minDist * minDist + 0.0005);
  col = vec3(0.0, 1.0, 0.8) * glow * (1.0 + audioMod * 2.0);
  col /= (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
