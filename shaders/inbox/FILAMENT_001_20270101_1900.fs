/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Branching electrical plasma veins snap and writhe outward from a hidden center, casting sharp branching forks of violet and white lightning across the dark field.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float noise(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}
float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for (int i = 0; i < 3; i++) {
    f += w * noise(p);
    p *= 2.0;
    w *= 0.5;
  }
  return f;
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  a = mod(a, 6.2831853 / uSymmetry) - 3.14159265 / uSymmetry;
  vec2 p = vec2(cos(a), sin(a)) * r * uScale;
  p += vec2(sin(t), cos(t));
  float f = fbm(p);
  float ridged = 1.0 - abs(sin(f * 6.2831853 + t * 2.0));
  ridged = pow(ridged, uTightness);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.0;
  vec3 col = vec3(0.5, 0.1, 0.9) * ridged * (2.0 + audioBoost);
  col += vec3(0.9, 0.9, 1.0) * pow(ridged, 2.0) * 1.5;
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
