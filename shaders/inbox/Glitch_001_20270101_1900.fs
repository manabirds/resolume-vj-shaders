/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Violent horizontal slice displacements tear across the screen, scattering red, green, and blue color channels into sharp, strobe-lit cybernetic tearing lines.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSliceCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 32.0 }, { "NAME": "uGlitchFreq", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float sliceId = floor(uv.y * uSliceCount);
  float noise = fract(sin(sliceId * 12.9898 + floor(t * uGlitchFreq) * 78.233) * 43758.5453);
  float displacement = (noise > 0.7 ? (noise - 0.7) * 3.33 : 0.0) * uIntensity * (0.5 + 0.5 * sin(t));
  vec2 uvR = uv + vec2(displacement * 0.05, 0.0);
  vec2 uvG = uv + vec2(-displacement * 0.03, 0.0);
  vec2 uvB = uv + vec2(displacement * 0.02, 0.0);
  float patR = sin(uvR.x * 20.0 + t * 5.0) * cos(uvR.y * 15.0 - t);
  float patG = cos(uvG.x * 25.0 - t * 4.0) * sin(uvG.y * 20.0 + t);
  float patB = sin(uvB.x * 15.0 + t * 3.0) * cos(uvB.y * 25.0 - t * 2.0);
  vec3 col = vec3(patR, patG, patB);
  col = abs(col);
  col = pow(col, vec3(1.5)) * uGlow;
  col += vec3(noise * 0.2, noise * 0.4, noise * 0.8) * step(0.8, noise);
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
