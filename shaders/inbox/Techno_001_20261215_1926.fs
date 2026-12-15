/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Steel Monoliths with Industrial Laser Grid",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarGrid", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "beamIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "monolithDepth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicReflect", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.1, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);

  vec2 gridUV = uv * pillarGrid;
  vec2 cellId = floor(gridUV);
  vec2 cellUV = fract(gridUV) - 0.5;

  float heightOffset = sin(cellId.x * 1.5 + cellId.y * 1.2 + ang) * 0.08;
  float boxD = sdBox(cellUV, vec2(0.38 + heightOffset, 0.38 - heightOffset));

  float eps = 0.005;
  vec2 grad = vec2(
    sdBox(cellUV + vec2(eps, 0.0), vec2(0.38, 0.38)) - sdBox(cellUV - vec2(eps, 0.0), vec2(0.38, 0.38)),
    sdBox(cellUV + vec2(0.0, eps), vec2(0.38, 0.38)) - sdBox(cellUV - vec2(0.0, eps), vec2(0.38, 0.38))
  );
  vec3 n = normalize(vec3(-grad, eps * 1.5));
  vec3 lightDir = normalize(vec3(cos(ang * 0.5), sin(ang * 0.5), 0.6));
  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(n, normalize(lightDir + vec3(0.0, 0.0, 1.0))), 0.0, 1.0), 16.0) * metallicReflect * 2.0;

  float pillarMask = smoothstep(0.01, 0.0, boxD);
  vec3 steelCol = vec3(0.18, 0.20, 0.22) * diff + vec3(0.85, 0.9, 0.95) * spec;

  float laserX = smoothstep(0.02, 0.0, abs(cellUV.x));
  float laserY = smoothstep(0.02, 0.0, abs(cellUV.y));
  float laserGrid = (laserX + laserY) * (1.0 - pillarMask) * beamIntensity * (0.8 + beat * 2.0);

  vec3 col = steelCol * pillarMask;
  col += laserColor.rgb * laserGrid * glowIntensity;
  col += laserColor.rgb * exp(-length(uv) * 3.0) * beat * 0.8 * glowIntensity;

  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
