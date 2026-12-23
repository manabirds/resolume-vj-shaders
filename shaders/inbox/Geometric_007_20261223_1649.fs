/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Fractal Wire Polygrid [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uFolds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.0);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  vec2 p = uv * (2.0 / uScale);
  // Safe center zone for DJ Logo
  float centerDist = length(p);
  float safeCut = smoothstep(0.2, 0.45, centerDist);

  float an = 6.2831853 / floor(uFolds);
  vec3 col = vec3(0.0);

  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = atan(p.y, p.x);
    ang = mod(ang + 3.14159265, an) - 0.5 * an;
    p = vec2(cos(ang), sin(ang)) * length(p);
    
    p = abs(p) - vec2(0.45 + 0.1 * fi + kick * 0.05);
    p = rot(loopT * 0.35 + fi * 0.5) * p;
    
    // Multi-segment wire lines
    float d = abs(dot(p, vec2(0.7071)) - 0.25);
    float circleD = abs(length(p) - (0.3 + 0.05 * fi));
    float segD = min(d, circleD);

    float edge = 1.0 - smoothstep(0.0, max(fwidth(segD) * 1.5, 0.002), segD);
    float glow = (0.0025 / (segD + 0.003)) * uGlow;
    
    vec3 c = mix(vec3(0.0, 0.85, 1.0), vec3(0.95, 0.2, 0.6), sin(fi + loopT) * 0.5 + 0.5);
    col += c * (edge * 1.5 + glow) * exp(-fi * 0.4);
  }

  col *= safeCut;
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
