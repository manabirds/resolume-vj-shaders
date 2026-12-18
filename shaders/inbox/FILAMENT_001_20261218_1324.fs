/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Electric Plasma Filament Arc Discharge",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1,0)), f.x), mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * tau;
  
  float a = atan(uv.y, uv.x);
  float r = length(uv);
  a = mod(a, tau / uSymmetry) - (tau / uSymmetry) * 0.5;
  vec2 symUV = vec2(cos(a), sin(a)) * r * uScale;
  
  vec2 tVec = vec2(cos(t), sin(t));
  float n = noise(symUV + tVec);
  float ridge = 1.0 - abs(n * 2.0 - 1.0);
  float arc = pow(ridge, uTightness);
  
  vec3 col = vec3(0.2, 0.6, 1.0) * arc * 2.5;
  col += vec3(0.8, 0.3, 1.0) * pow(arc, 2.0) * (1.0 + pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5) * 1.5);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.1, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.2, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
