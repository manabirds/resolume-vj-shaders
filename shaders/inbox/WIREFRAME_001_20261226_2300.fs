/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A retro-futuristic perspective wireframe landscape scrolls endlessly toward a glowing horizon bloom.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float horizonY = -0.1;
  vec3 col = vec3(0.0);
  if (uv.y < horizonY) {
    float perspective = 1.0 / max(horizonY - uv.y, 0.001);
    vec2 p = vec2(uv.x * perspective, perspective * 1.5 - TIME * uSpeed);
    vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
    float lineDist = min(grid.x, grid.y);
    float gridMask = 1.0 - min(lineDist, 1.0);
    float mtn = sin(p.x * 2.0) * cos(p.y * 0.5) * uMountainHeight;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float heightMask = smoothstep(0.0, 1.0, perspective * 0.1 + mtn * audioP);
    col = mix(vec3(0.0, 0.5, 1.0), vec3(0.0, 0.9, 0.8), heightMask) * gridMask * perspective * 0.15;
    col += vec3(0.7, 0.2, 1.0) * uHorizonGlow * smoothstep(0.0, 0.5, horizonY - uv.y);
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
