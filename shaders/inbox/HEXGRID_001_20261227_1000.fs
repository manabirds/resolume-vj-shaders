/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bowed axial honeycomb cells ripple over an invisible domed horizon, flashing crisp quantized energy wavefronts across wide pitch-black perimeter negative space for LED compositing.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

vec4 hexCoords(vec2 uv) {
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(uv, r) - h;
  vec2 b = mod(uv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = uv - gv;
  return vec4(gv, id);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float rLen = length(uv);
  
  // Bowed spherical dome lens projection
  float dome = 1.0 + 0.35 * rLen * rLen;
  vec2 p = uv * dome * uScale;
  
  // 8-second seamless looping phase
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float pulse = pow(clamp(uAudioMid + 0.2 * audioMid, 0.0, 1.0), 2.5);
  
  vec4 h = hexCoords(p);
  float d = hexDist(h.xy);
  float edge = 0.5 - d;
  float border = smoothstep(uEdgeWidth, 0.0, abs(edge));
  
  // Dual wave modes: Radial pulse ring vs Diagonal scan
  float radialWave = sin(length(h.zw) * 0.75 - t * 2.0);
  float scanWave = sin((h.z + h.w) * 0.45 - t * 2.5);
  float wave = mix(radialWave, scanWave, uWaveMode);
  
  // Quantized energy wavefront & cell flash
  float quantWave = smoothstep(0.4, 0.95, wave);
  float flash = sin(dot(h.zw, vec2(12.9898, 78.233)) + t * 4.0) * 0.5 + 0.5;
  flash = pow(flash, 8.0) * pulse * 2.0;
  
  vec3 colCyan = vec3(0.0, 0.9, 1.0);
  vec3 colIce = vec3(0.4, 0.7, 1.0);
  vec3 colMagenta = vec3(1.0, 0.1, 0.6);
  
  vec3 waveCol = mix(colCyan, colMagenta, 0.5 + 0.5 * sin(h.z * 0.2 + t));
  waveCol = mix(waveCol, colIce, quantWave);
  
  vec3 col = border * waveCol * (1.2 + 2.0 * quantWave + flash);
  
  // Center safe negative space for DJ logo/Layer 2
  float centerVoid = smoothstep(0.15, 0.45, rLen);
  col *= centerVoid;
  
  // Tonemapping & black-floor alpha extraction
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
