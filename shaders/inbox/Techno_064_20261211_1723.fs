/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "trussCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.1, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.6, 0.7, 0.8, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;

  float slide = (sin(t) * 0.5 + 0.5) * gateOpening + (audioBass * 0.08);
  float gateL = step(uv.x, -slide);
  float gateR = step(slide, uv.x);

  vec2 lightPos = vec2(sin(t) * 0.6, cos(t) * 0.4);
  vec3 N = normalize(vec3(0.0, uv.y * 0.3, 0.5));
  vec3 L = normalize(vec3(lightPos - uv, 0.6));
  float metalShade = max(dot(N, L), 0.0) * 0.5 + pow(max(dot(reflect(-L, N), vec3(0.0,0.0,1.0)), 0.0), 8.0) * 0.6;

  vec3 col = vec3(0.0);
  float edgeL = abs(uv.x - (-slide));
  float edgeR = abs(uv.x - slide);
  float laserRim = (0.003 / (edgeL + 0.003)) + (0.003 / (edgeR + 0.003));

  col += laserColor.rgb * laserRim * beamGlow;
  if (gateL > 0.5 || gateR > 0.5) {
    float truss = abs(fract(uv.y * trussCount + abs(uv.x) * 1.5) - 0.5);
    float trussLine = smoothstep(0.05, 0.0, truss);
    col += metalColor.rgb * metalShade * 0.4 + metalColor.rgb * trussLine * 0.25;
  }

  float hazardStripe = sin((uv.x + uv.y) * 40.0);
  if (abs(uv.x) < slide && abs(uv.y) < 0.06) {
    col += laserColor.rgb * step(0.0, hazardStripe) * (0.8 + audioBass * 0.5);
  }

  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
