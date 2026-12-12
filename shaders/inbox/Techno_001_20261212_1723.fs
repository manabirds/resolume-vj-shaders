/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarWidth", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.05, "MAX": 0.4 },
    { "NAME": "slideAmount", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalBase", "TYPE": "color", "DEFAULT": [0.25, 0.28, 0.32, 1.0] },
    { "NAME": "accentLaser", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.1, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  // Industrial sliding rhythm synced with beat
  float beatMotion = sin(t) * slideAmount;
  vec2 p = uv;
  p.x = abs(p.x) - beatMotion;

  // Interlocking Brutalist Columns
  float colIndex = floor(p.x / pillarWidth);
  float inCol = mod(p.x, pillarWidth) - 0.5 * pillarWidth;
  float vShift = sin(colIndex * 1.57 + t) * 0.15;
  float gateY = p.y + vShift;

  float blockD = max(abs(inCol) - pillarWidth * 0.42, abs(fract(gateY * 2.5) - 0.5) - 0.45);
  float mask = smoothstep(0.01, -0.01, blockD);

  // Brushed metal 2.5D normal highlight
  vec3 lightPos = vec3(sin(t) * 0.5, cos(t) * 0.5, 0.6);
  vec3 n = normalize(vec3(inCol * 5.0, 0.0, 0.4));
  vec3 lightDir = normalize(lightPos - vec3(p, 0.0));
  float spec = pow(max(dot(reflect(-vec3(0,0,1), n), lightDir), 0.0), 18.0);
  vec3 metal = metalBase.rgb * (0.2 + 0.8 * max(dot(n, lightDir), 0.0)) + vec3(spec * 0.8);

  // Laser rim accents along pillars
  float edge = smoothstep(0.02, 0.002, abs(blockD));
  vec3 laser = accentLaser.rgb * edge * glowIntensity * (1.2 + audioBass * 0.6);

  vec3 finalCol = metal * mask + laser;

  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
  finalCol = mix(finalCol, finalCol * hCol * 1.5, 0.3);

  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), alpha);
}
