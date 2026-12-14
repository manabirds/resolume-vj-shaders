/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.1, 1.0] },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.25, 0.3, 0.38, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float xMod = abs(uv.x);
  float gateStep = 1.0 / pillarCount;
  float gateID = floor(xMod / gateStep);
  float inGateX = mod(xMod, gateStep) - gateStep * 0.5;

  float gateSlide = sin(gateID * 1.5 + t) * 0.15;
  float yMod = uv.y + gateSlide;
  float pillar = max(abs(inGateX) - gateStep * 0.38, abs(yMod) - 0.65);

  vec3 norm = normalize(vec3(inGateX * 8.0, yMod * 2.0, 0.4));
  vec3 lightPos = vec3(cos(t) * 0.8, sin(t) * 0.5, 0.7);
  float diff = max(dot(norm, normalize(lightPos - vec3(uv, 0.0))), 0.0);
  float spec = pow(diff, 18.0) * metalReflect;

  vec3 col = steelColor.rgb * diff + vec3(0.8, 0.9, 1.0) * spec;
  col *= step(pillar, 0.0);

  float lBeam1 = 0.006 / (abs(uv.y - 0.4 + beat * 0.05) + 0.005);
  float lBeam2 = 0.006 / (abs(uv.y + 0.4 - beat * 0.05) + 0.005);
  float vLaser = 0.004 / (abs(inGateX) + 0.008);

  vec3 laser = laserColor.rgb * (lBeam1 + lBeam2 + vLaser * 0.5) * laserGlow;
  laser *= (1.0 + 0.6 * audioHigh);
  col += laser;

  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
