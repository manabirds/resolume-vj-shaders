/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Brutalist Metal Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "trussDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.1, 1.0] },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv;
  vec2 symP = vec2(abs(p.x), p.y);

  // Sliding Blast Gate
  float slide = sin(t) * 0.15 + gateOpening + beat * 0.1;
  float gateD = symP.x - slide;
  float chamfer = max(gateD, (symP.x + abs(symP.y * 0.8) - (slide + 0.35)));

  // Brushed metal 2.5D normal
  vec2 eps = vec2(0.002, 0.0);
  float h0 = smoothstep(0.0, 0.02, chamfer);
  float hx = smoothstep(0.0, 0.02, (symP.x + eps.x) - slide);
  vec3 n = normalize(vec3(hx - h0, 0.0, 0.04));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);

  // Metal Base & Grooves
  float ribs = sin(symP.y * trussDensity + cos(t) * 2.0);
  float metalBody = (1.0 - h0) * (diff * 0.6 + spec * 0.8 + 0.15 * ribs);
  vec3 col = vec3(metalBody * 0.7, metalBody * 0.75, metalBody * 0.85);

  // Laser Beams & Rim Glow
  float edgeGlow = exp(-abs(chamfer) * 45.0);
  vec3 beamColor = mix(accentColor.rgb, vec3(0.1, 0.85, 1.0), sin(t + hueShift * 6.28318) * 0.5 + 0.5);
  col += beamColor * edgeGlow * (2.0 + beat * 3.0) * laserIntensity;

  // Structural wireframe grid in background
  vec2 gridUV = fract(uv * 12.0) - 0.5;
  float gridLine = smoothstep(0.06, 0.0, min(abs(gridUV.x), abs(gridUV.y)));
  col += vec3(0.2, 0.25, 0.3) * gridLine * (1.0 - smoothstep(0.4, 0.8, length(uv))) * 0.5;

  // Tone-mapping and black floor
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
