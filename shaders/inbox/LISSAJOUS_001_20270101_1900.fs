/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous parametric curves trace looping geometric knots with glowing persistent afterglow trails that fade smoothly into a deep, pitch-black void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float minDist = 10.0;
  for (int i = 0; i < 48; i++) {
    float ft = float(i) / 48.0 * 6.2831853;
    float x = 0.55 * sin(uFreqA * ft + t);
    float y = 0.55 * sin(uFreqB * ft);
    vec2 pt = vec2(x, y);
    minDist = min(minDist, length(uv - pt));
  } 
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5;
  float intensity = uGlow / (minDist * minDist + 0.001);
  vec3 col = vec3(0.1, 0.9, 0.8) * intensity * (1.0 + audioBoost);
  col += vec3(0.8, 0.2, 1.0) * (uGlow / (minDist + 0.05));
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
