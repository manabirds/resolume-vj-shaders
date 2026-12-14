/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Industrial Metal Gate & Laser Grid Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "columnCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "gateSlideSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "laserBrightness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  // Heavy sliding brutalist blast monoliths
  float colSpacing = 1.6 / columnCount;
  float colId = floor(uv.x / colSpacing);
  float colX = mod(uv.x, colSpacing) - colSpacing * 0.5;

  float slideDir = mod(abs(colId), 2.0) == 0.0 ? 1.0 : -1.0;
  float slideY = sin(loopT * gateSlideSpeed + colId * 1.2) * 0.35 * (1.0 + 0.3 * audioBass);
  vec2 blockP = vec2(colX, uv.y - slideY);
  float bSDF = boxSDF(blockP, vec2(colSpacing * 0.42, 0.45));

  // Surface normal estimation for 2.5D brushed gunmetal
  vec2 eps = vec2(0.008, 0.0);
  vec3 norm = normalize(vec3(boxSDF(blockP + eps.xy, vec2(colSpacing * 0.42, 0.45)) - boxSDF(blockP - eps.xy, vec2(colSpacing * 0.42, 0.45)),
                             boxSDF(blockP + eps.yx, vec2(colSpacing * 0.42, 0.45)) - boxSDF(blockP - eps.yx, vec2(colSpacing * 0.42, 0.45)),
                             0.18));

  vec3 lightPos = vec3(cLoop.x * 0.8, cLoop.y * 0.8, 0.7);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), metalRoughness);
  float bevel = smoothstep(0.015, -0.015, bSDF);

  // Gunmetal texture
  vec3 metal = (vec3(0.12, 0.13, 0.15) * (diff + 0.1) + vec3(0.7, 0.75, 0.8) * spec) * bevel;

  // Intense Industrial laser tripwires behind the monolithic gates
  float laserY = abs(sin(uv.y * 10.0 + cLoop.x * 2.0));
  float laserLine = (0.012 / (abs(laserY) + 0.006)) * laserBrightness * (0.8 + 0.6 * audioHigh);
  vec3 laserCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + hueShift * 6.2831853);
  vec3 laserGlow = laserCol * laserLine * (1.0 - bevel * 0.75);

  // Hazard diagonal neon stripes on blast gate borders
  float hazard = step(0.5, fract((blockP.x + blockP.y) * 20.0)) * smoothstep(0.02, 0.0, abs(bSDF)) * bevel;
  metal += laserCol * hazard * 0.6;

  vec3 finalCol = metal + laserGlow;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
