/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black Hole Event Horizon Corona",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  float swirlTheta = theta + uSwirl / max(r, 0.05) - t;

  float audioKick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.8;
  float diskFalloff = exp(-abs(r - uRadius) * (uCorona - audioKick * 3.0));

  float filament = sin(swirlTheta * 6.0) * cos(r * 40.0 - t * 3.0);
  filament += 0.5 * sin(swirlTheta * 12.0 + t * 2.0);
  filament = abs(filament);

  float beam = smoothstep(0.0, 1.0, filament) * diskFalloff;
  float ringGlow = exp(-abs(r - uRadius) * 25.0) * 1.5;
  
  float shadow = smoothstep(uRadius * 0.95, uRadius * 1.02, r);
  float intensity = (beam + ringGlow) * shadow;

  vec3 cyan = hsv2rgb(vec3(fract(0.55 + hueShift), 0.85, 1.0));
  vec3 gold = hsv2rgb(vec3(fract(0.12 + hueShift), 0.9, 1.0));
  vec3 col = mix(gold, cyan, clamp((r - uRadius) * 3.0, 0.0, 1.0)) * intensity;

  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
