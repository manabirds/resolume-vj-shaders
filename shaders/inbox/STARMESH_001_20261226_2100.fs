/*{ "ISFVSN": "2.0", "DESCRIPTION": "An intricate sacred-geometry star polygon wireframe lattice spins slowly at the periphery, framing a pristine circular dark core suitable for large brand logos. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float aLow = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  float theta = atan(uv.y, uv.x) + t * 0.2;
  float sector = 6.2831853 / uVertices;
  float ang = mod(theta, sector) - sector * 0.5;
  vec2 p = vec2(cos(ang), sin(ang)) * r;
  float d = abs(p.y - (uChordStep * 0.1 * (r - uCenterGap)));
  float lineW = max(fwidth(d), 0.003);
  float lattice = smoothstep(lineW * 2.0, 0.0, d) * smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
  vec3 col = vec3(0.0);
  if (r > uCenterGap) {
    vec3 c = 0.5 + 0.5 * cos(6.2831853 * (r * 2.0 + vec3(0.0, 0.2, 0.4) + t * 0.1));
    col = c * lattice * uGlow * (1.0 + aLow * 1.2);
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
  gl_FragColor = vec4(col * alpha, alpha);
}
