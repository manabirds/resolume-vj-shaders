/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-velocity cometary vectors streak outward from a void center, forming intense linear trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioBoost = 1.0 + 3.0 * shapeAudio(uAudioLow);
  vec3 col = vec3(0.0);
  if (r > uSpread) {
    for (int i = 0; i < 4; i++) {
      float id = float(i);
      float seed = fract(sin(id * 127.1 + th * 2.0) * 43758.5453);
      float distFactor = fract(seed + t * (0.5 + id * 0.2) * audioBoost);
      float streakR = distFactor * 1.2;
      float d = abs(r - streakR);
      float lengthMask = smoothstep(uTrailLength, 0.0, d);
      float angleMod = abs(fract(th * (2.0 + id) / 3.14159 - t) - 0.5);
      float intensity = lengthMask * smoothstep(0.5, 0.0, angleMod) * (1.0 / (distFactor + 0.1));
      vec3 tint = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), seed);
      if (id == 2.0) tint = vec3(1.0);
      col += tint * intensity * uDensity * 0.7;
    }
  }
  col = acesApprox(col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
