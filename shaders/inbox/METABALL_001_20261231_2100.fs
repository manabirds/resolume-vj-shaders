/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Metallic blob shapes merge and separate seamlessly while reflecting bright neon rim lighting along their contours.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 getBlobPos(int i, float t) {
  float fi = float(i);
  float angle = t * (0.5 + fi * 0.15) + fi * 1.2;
  float rad = 0.25 + 0.15 * sin(t * 0.7 + fi);
  return vec2(cos(angle), sin(angle)) * rad;
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lp = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = lp * 6.2831853;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float phi = 0.0;
  vec2 grad = vec2(0.0);
  int maxBlobs = int(uBlobCount + 0.5);
  for(int i = 0; i < 10; i++) {
    if(i < maxBlobs) {
      vec2 bp = getBlobPos(i, t);
      vec2 d = uv - bp;
      float d2 = dot(d, d) + 0.001;
      float inv = 0.01 / d2;
      phi += inv;
      grad -= 2.0 * inv * d / d2;
    }
  }
  float threshold = 0.5 + audioBoost * 0.2;
  float mask = smoothstep(threshold - uSmoothness, threshold + uSmoothness, phi);
  vec3 N = normalize(vec3(grad, 0.5));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0));
  float diff = max(dot(N, lightDir), 0.0);
  float rim = 1.0 - max(dot(N, vec3(0.0, 0.0, 1.0)), 0.0);
  vec3 chromeCol = mix(vec3(0.1, 0.2, 0.4), vec3(0.8, 0.9, 1.0), diff);
  chromeCol += vec3(0.0, 0.7, 1.0) * pow(rim, 2.0) * uChromeContrast;
  vec3 col = mix(vec3(0.02, 0.02, 0.05), chromeCol, mask);
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
