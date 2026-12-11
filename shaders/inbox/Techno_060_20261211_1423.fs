/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "monolithOpen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularBrushed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentLaser", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.15, 1.0] },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.8, 0.85, 0.9, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatImpact = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.6 + 0.4 * audioBass);

  vec2 p = uv / max(scale, 0.2);
  vec3 col = vec3(0.0);

  // Sliding Brutalist Steel Blast Gates
  float slide = sin(tLoop) * 0.15 + monolithOpen * 0.2 + beatImpact * 0.06;
  vec2 pLeft = p - vec2(-0.35 - slide, 0.0);
  vec2 pRight = p - vec2(0.35 + slide, 0.0);

  float dLeft = sdBox(pLeft, vec2(0.25, 0.65));
  float dRight = sdBox(pRight, vec2(0.25, 0.65));
  float dGates = min(dLeft, dRight);

  // 2.5D Directional Brushed Gunmetal Lighting
  if (dGates < 0.02) {
    vec3 lightDir = normalize(vec3(cos(tLoop * 2.0) * 0.8, 0.5, 0.8));
    float brushedNoise = sin(p.y * 180.0) * 0.06;
    float diff = max(dot(vec3(0.0, 0.0, 1.0), lightDir), 0.0) + brushedNoise;
    float spec = pow(max(dot(reflect(-lightDir, vec3(0.0, 0.0, 1.0)), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    vec3 steel = steelColor.rgb * (diff * 0.5 + 0.2) + vec3(1.0) * spec * specularBrushed * 0.8;
    col = steel * smoothstep(0.015, -0.005, dGates);
  }

  // Neon Industrial Laser Rails & Hazard Trusses
  float laserLine = abs(p.x) - (0.1 + slide);
  float laserGlow = 0.006 / (abs(laserLine) + 0.008) * (1.0 + beatImpact * 1.5);
  col += accentLaser.rgb * laserGlow * step(abs(p.y), 0.7);

  // Industrial Horizontal Floor Markers
  float stripe = sin(p.y * 36.0) * 0.5 + 0.5;
  float stripeGlow = smoothstep(0.7, 0.95, stripe) * smoothstep(0.4, 0.1, abs(p.x));
  col += vec3(0.9, 0.95, 1.0) * stripeGlow * 0.4;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
