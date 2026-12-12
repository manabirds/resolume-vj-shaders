/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy architectural Techno Brutalist metal monoliths and sliding blast gates with sharp normal highlights.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.05, 1.0] },
    { "NAME": "monolithTint", "TYPE": "color", "DEFAULT": [0.22, 0.24, 0.28, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatHit = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * (audioBass * 0.6 + 0.2);

  vec3 col = vec3(0.01, 0.012, 0.015);

  // Orbiting dynamic industrial light
  vec3 lightSource = vec3(sin(t) * 0.8, cos(t) * 0.5, 0.65);

  // Sliding hydraulic blast gate structures
  float slide = sin(t) * 0.15;
  vec2 pLeft = uv - vec2(-0.45 * gateWidth - slide, 0.0);
  vec2 pRight = uv - vec2(0.45 * gateWidth + slide, 0.0);

  float dLeft = sdBox(pLeft, vec2(0.35, 0.85));
  float dRight = sdBox(pRight, vec2(0.35, 0.85));
  float gateField = min(dLeft, dRight);

  // Monolith normal & metallic specular calculation
  if (gateField < 0.02) {
    vec2 eps = vec2(0.003, 0.0);
    float gx = sdBox(uv + eps.xy, vec2(0.35, 0.85)) - sdBox(uv - eps.xy, vec2(0.35, 0.85));
    float gy = sdBox(uv + eps.yx, vec2(0.35, 0.85)) - sdBox(uv - eps.yx, vec2(0.35, 0.85));
    vec3 n = normalize(vec3(gx, gy, 0.2));
    vec3 lDir = normalize(lightSource - vec3(uv, 0.1));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 20.0) * metalSpecular;

    // Industrial horizontal ventilation slits on monoliths
    float slits = step(0.5, fract(uv.y * 24.0)) * 0.15;
    col = (monolithTint.rgb * (0.35 + 0.65 * diff) - slits + spec) * smoothstep(0.02, -0.01, gateField);
  }

  // High-intensity center vertical laser beam & safety line
  float centerLaser = 0.004 / (abs(uv.x) + 0.012);
  vec3 lCol = mix(laserColor.rgb, vec3(0.1, 0.9, 1.0), hueShift);
  col += lCol * centerLaser * laserGlow * (1.0 + beatHit * 1.5);

  // Horizontal safety strobe markers
  float marker = smoothstep(0.01, 0.0, abs(abs(uv.y) - 0.75)) * step(0.3, fract(uv.x * 16.0 + t));
  col += laserColor.rgb * marker * 0.8;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
