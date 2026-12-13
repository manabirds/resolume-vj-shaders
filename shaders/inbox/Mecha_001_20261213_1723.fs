/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha Turbine Reactor Core",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "hazardColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float gear1Rot = loopTime * 0.75;
  float teeth1 = cos(a * gearTeeth + gear1Rot * 4.0) * 0.02;
  float gear1Dist = abs(r - (coreRadius + 0.2 + teeth1));
  float g1 = 0.003 / (gear1Dist + 0.004);

  float gear2Rot = -loopTime * 0.5;
  float teeth2 = cos(a * (gearTeeth * 1.5) + gear2Rot * 4.0) * 0.015;
  float gear2Dist = abs(r - (coreRadius + 0.38 + teeth2));
  float g2 = 0.003 / (gear2Dist + 0.004);

  float coreBall = smoothstep(coreRadius * (1.0 + beat * 0.2), 0.0, r);
  float coreEdge = 0.005 / (abs(r - coreRadius) + 0.005);

  float blades = abs(sin(a * 6.0 + loopTime * 2.0));
  float turbine = smoothstep(0.4, 0.0, abs(blades - 0.5)) * step(coreRadius, r) * step(r, coreRadius + 0.2);

  vec2 gridUV = abs(fract(uv * 12.0) - 0.5);
  float reticle = step(0.48, max(gridUV.x, gridUV.y)) * smoothstep(0.7, 0.4, r) * 0.25;

  vec3 cColor = coreColor.rgb;
  vec3 hColor = hazardColor.rgb;
  if(hueShift > 0.001) {
    cColor = hsv2rgb(vec3(fract(rgb2hsv(cColor).x + hueShift), rgb2hsv(cColor).y, rgb2hsv(cColor).z));
    hColor = hsv2rgb(vec3(fract(rgb2hsv(hColor).x + hueShift), rgb2hsv(hColor).y, rgb2hsv(hColor).z));
  }

  vec3 col = cColor * (coreBall * 1.5 + coreEdge * 1.2 + g1 * 0.9);
  col += hColor * (g2 * 0.8 + turbine * 0.6 + reticle);
  col *= glowIntensity;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
