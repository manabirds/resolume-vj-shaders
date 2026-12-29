/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A golden-ratio Fibonacci phyllotaxis spiral unfolds thousands of glowing diamond nodes outward into space, creating an intricate mathematically precise cosmic rosette. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 25.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.02, "MAX": 0.3 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
    return;
  }
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0);
  float spiral = sin(uArmA * theta + log(r + 1e-3) * 3.0 - t);
  float node = smoothstep(0.7, 1.0, abs(spiral)) * uGlow;
  vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.1, 0.9), r) * node;
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
