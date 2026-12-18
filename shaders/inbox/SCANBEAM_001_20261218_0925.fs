/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Volumetric laser scan beams for Layer 3 overlay",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 acesTonemap(vec3 x) {
  const float a = 2.51;
  const float b = 0.03;
  const float c = 2.43;
  const float d = 0.59;
  const float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.8;

  vec3 col = vec3(0.0);
  float count = floor(uBeamCount);

  for (int i = 0; i < 16; i++) {
    if (float(i) >= count) break;
    float fi = float(i) / count;
    float angle = fi * 6.2831853 + sin(t + fi * 3.14159) * uSpread;
    vec2 dir = vec2(cos(angle), sin(angle));
    
    // Line distance from center beam
    float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
    float along = dot(uv, dir);
    
    // Exponential core glow falloff
    float core = exp(-dist * (uSharpness + kick * 12.0));
    float falloff = smoothstep(1.2, 0.1, abs(along));
    
    vec3 beamCol = 0.5 + 0.5 * cos(vec3(0.0, 1.8, 3.5) + fi * 4.0 + t * 0.5);
    col += beamCol * (core * falloff * (1.0 + kick * 1.5));
  }

  col = acesTonemap(col);
  
  // Black-floor clipping to prevent floating noise
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
