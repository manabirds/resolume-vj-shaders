/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An optical diffraction grating interference pattern simulates 3-wavelength RGB dispersion across fine parallel microscopic grooves.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 spectralDispersion(float x, float disp) { return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5; }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float grating = sin(uv.x * uSlits * 3.14159 + t + bass * 2.0);
  float inter = cos(uv.y * uSlits * 2.0 - t * 1.5);
  float beamPattern = pow(abs(grating * inter), uBeamSharpness);
  float phaseCoord = uv.x * uScale + t * 0.5;
  vec3 col = spectralDispersion(phaseCoord, uDispersion) * beamPattern * uGlow;
  col += vec3(0.1, 0.4, 0.8) * high * exp(-r * 4.0);
  col /= (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  col *= smoothstep(uCenterDim, uCenterDim + 0.2, r);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
