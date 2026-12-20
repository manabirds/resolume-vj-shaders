/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous Curves",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float theta = loopProg * 6.2831853;
  float boost = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 1.5;

  vec3 col = vec3(0.0);
  for (int pass = 0; pass < 3; pass++) {
    float pOffset = float(pass) * 0.28;
    vec3 pCol = hsv2rgb(vec3(fract(0.5 + float(pass) * 0.15 + hueShift), 0.8, 1.0));
    if (pass == 2) pCol = mix(pCol, vec3(1.0), 0.5);
    float minDist = 1e5;
    vec2 prevP = vec2(sin(uFreqA * (theta - pOffset)) * 0.4, sin(uFreqB * (theta - pOffset)) * 0.4);
    for (int i = 1; i <= 48; i++) {
      float tSub = theta - pOffset + float(i) * 0.065;
      vec2 curP = vec2(sin(uFreqA * tSub) * 0.4, sin(uFreqB * tSub) * 0.4);
      minDist = min(minDist, segDist(uv, prevP, curP));
      prevP = curP;
    }
    float g = (uGlow * (1.0 + boost)) / (minDist * minDist * 45.0 + 0.0035);
    col += pCol * g;
  }

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
