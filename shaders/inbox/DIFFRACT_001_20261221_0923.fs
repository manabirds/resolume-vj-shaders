/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Optical diffraction grating laser pattern [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 spectralDispersion(float x, float disp) {
  return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float fringe = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.4;

  float rot = tLoop * 0.25;
  mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  vec2 p = m * uv;

  float crossBeam = exp(-abs(p.x) * uBeamSharpness) + exp(-abs(p.y) * uBeamSharpness);
  float grating = sin(p.x * uSlits + tLoop) * sin(p.y * uSlits - tLoop);
  float diffVal = p.x * p.y * (uSlits * 2.5) + fringe;
  vec3 specCol = spectralDispersion(diffVal, uDispersion);

  vec3 col = specCol * (grating * 0.5 + 0.5) * crossBeam * 2.0 * uGlow;
  float centerCore = (0.015 / (r + 0.01)) * (1.0 + kick * 2.5);
  col += vec3(0.9, 0.95, 1.0) * centerCore;

  if (uCenterDim > 0.0) {
    col *= smoothstep(0.08 * uCenterDim, 0.25 * uCenterDim, r);
  }

  col = rgbHue(col, hueShift);
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
