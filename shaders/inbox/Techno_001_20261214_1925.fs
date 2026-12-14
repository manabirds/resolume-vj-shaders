/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentLaser", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 8.0) + audioBass * 0.5;
  
  // Structural layout: heavy interlocking blast gates sliding horizontally
  vec2 gridUV = uv * gateDensity;
  float rowId = floor(gridUV.y);
  float dir = mod(rowId, 2.0) == 0.0 ? 1.0 : -1.0;
  gridUV.x += sin(t) * dir * 0.8;
  
  vec2 cellUV = fract(gridUV) - 0.5;
  float cellId = floor(gridUV.x);
  
  // Slit and bevel height
  float dBox = boxSDF(cellUV, vec2(0.42, 0.42));
  float height = clamp(1.0 - smoothstep(0.0, 0.12, dBox), 0.0, 1.0);
  
  // Analytical 2.5D normal via finite differences
  vec2 eps = vec2(0.015, 0.0);
  float hx1 = 1.0 - smoothstep(0.0, 0.12, boxSDF(cellUV - eps.xy, vec2(0.42, 0.42)));
  float hx2 = 1.0 - smoothstep(0.0, 0.12, boxSDF(cellUV + eps.xy, vec2(0.42, 0.42)));
  float hy1 = 1.0 - smoothstep(0.0, 0.12, boxSDF(cellUV - eps.yx, vec2(0.42, 0.42)));
  float hy2 = 1.0 - smoothstep(0.0, 0.12, boxSDF(cellUV + eps.yx, vec2(0.42, 0.42)));
  
  vec3 normal = normalize(vec3((hx1 - hx2) * 5.0, (hy1 - hy2) * 5.0, 0.12));
  
  // Orbiting point light
  vec3 lightPos = vec3(cos(t) * 1.5, sin(t) * 1.5, 0.8);
  vec3 pos = vec3(uv, height * 0.2);
  vec3 lightDir = normalize(lightPos - pos);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, halfDir), 0.0), 32.0) * specularBoost;
  
  // Gunmetal metallic base
  vec3 metalCol = vec3(0.08, 0.09, 0.11) + diff * vec3(0.35, 0.38, 0.42) + spec * vec3(0.85, 0.9, 1.0);
  
  // Laser slit groove lines
  float groove = smoothstep(0.03, 0.0, abs(dBox));
  float centerSlit = smoothstep(0.03, 0.0, abs(cellUV.x)) + smoothstep(0.03, 0.0, abs(cellUV.y));
  centerSlit *= step(0.0, height);
  
  vec3 laser = accentLaser.rgb * (groove * 1.5 + centerSlit * 2.0) * laserGlow * (0.8 + beat * 0.8);
  
  vec3 col = metalCol * step(0.001, height) + laser;
  // Peripheral industrial vignette
  col *= 1.0 - smoothstep(0.6, 1.4, length(uv));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
