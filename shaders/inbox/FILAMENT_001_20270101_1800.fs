/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Branching plasma filaments and electric arc discharge veins crackle across a pure pitch-black background. [Layer3 / Blend: Add or Screen]",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0},
    {"NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0},
    {"NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  theta = mod(theta, 6.2831853 / uSymmetry);
  vec2 p = vec2(cos(theta), sin(theta)) * r * uScale;
  
  float n = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    p += vec2(sin(t + p.y), cos(t - p.x)) * 0.3;
    n += a * abs(noise(p));
    p *= 2.0;
    a *= 0.5;
  }
  
  float arc = pow(1.0 - abs(n * 2.0 - 1.0), uTightness);
  float audioMod = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioHigh;
  
  vec3 col = vec3(0.1, 0.7, 1.0) * arc * (1.5 + audioMod * 2.0);
  col += vec3(0.8, 0.9, 1.0) * pow(arc, 3.0);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
