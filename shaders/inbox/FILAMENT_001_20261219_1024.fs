/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Electric Arc Filament Discharge (Layer 3 Overlay)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedNoise(vec2 p) {
  return 1.0 - abs(noise(p) * 2.0 - 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));

  float angle = atan(uv.y, uv.x);
  float r = length(uv);
  float symSector = 6.2831853 / floor(uSymmetry);
  angle = abs(mod(angle, symSector) - symSector * 0.5);
  vec2 symUV = vec2(cos(angle), sin(angle)) * r;

  vec2 p = symUV * uScale;
  float f = 0.0;
  float amp = 1.0;
  for (int i = 0; i < 4; i++) {
    vec2 warp = vec2(ridgedNoise(p + tCircle), ridgedNoise(p + tCircle.yx + 2.5));
    f += ridgedNoise(p + warp * 0.8) * amp;
    p *= 2.0;
    amp *= 0.5;
  }

  float spark = pow(clamp(uAudioHigh > 0.0 ? uAudioHigh : audioHigh, 0.0, 1.0), 2.5);
  float filament = pow(clamp(f * 0.55, 0.0, 1.0), uTightness) * (1.2 + 2.0 * spark);
  filament *= smoothstep(1.1, 0.1, r);

  vec3 col = mix(vec3(0.05, 0.5, 1.0), vec3(0.9, 0.2, 1.0), f * 0.6) * filament * 2.5;
  col += vec3(0.8, 0.9, 1.0) * pow(filament, 2.0);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
