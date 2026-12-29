/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Razor-sharp laser scan beams sweep across the pitch-black void, leaving prolonged volumetric light trails in their wake.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uBeamCount) break;
    float fi = float(i);
    float angle = t + fi * (6.2831853 / uBeamCount);
    vec2 dir = vec2(cos(angle), sin(angle));
    float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
    float beam = pow(clamp(1.0 - dist * uSharpness, 0.0, 1.0), 2.0);
    beam *= (1.0 + audioP);
    vec3 beamCol = 0.5 + 0.5 * cos(6.2831853 * (fi * 0.1 + vec3(0.0, 0.33, 0.67)));
    col += beamCol * beam * 0.8;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
