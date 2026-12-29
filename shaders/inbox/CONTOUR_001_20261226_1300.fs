/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Razor-sharp topographical elevation contour lines flow across a pseudo-3D heightfield plane driven by smooth noise.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x * 2.0) * cos(p.y * 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  uv.y += uv.y * uTilt;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 flow = vec2(cos(t), sin(t)) * 0.5;
  
  float h = noise(uv + flow) * 0.5 + 0.5;
  float audioP = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  h += audioP * 0.1;
  
  float val = h * uLevels;
  float f = abs(fract(val) - 0.5) / max(fwidth(val), 0.0001);
  float line = smoothstep(1.5, 0.0, f);
  
  vec3 col = mix(vec3(0.0, 0.7, 0.9), vec3(0.9, 0.7, 0.2), h) * line * 1.5;
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
