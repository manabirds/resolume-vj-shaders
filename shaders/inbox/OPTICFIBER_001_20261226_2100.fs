/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Countless razor-thin optical fiber strands shoot outward from a pristine central circular logo safe zone, terminating in bright pinpoint sparks of sapphire illumination. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
    return;
  }
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0);
  float fiber = abs(sin(theta * uFiberCount));
  float streak = smoothstep(0.08, 0.0, fiber) / (r * 2.0);
  float spark = step(0.9, fract(r * 5.0 - t * 3.0));
  vec3 col = (vec3(0.0, 0.9, 1.0) * streak + vec3(1.0) * spark) * uGlow;
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
