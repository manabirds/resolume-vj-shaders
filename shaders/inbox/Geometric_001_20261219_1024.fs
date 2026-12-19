/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Matrix",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uComplexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRadiusScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(tLoop), sin(tLoop));

  float r = length(uv) / uRadiusScale;
  float a = atan(uv.y, uv.x);

  float n = floor(uSymmetry);
  float sector = 6.2831853 / n;
  a = mod(a + tLoop * 0.25, sector) - 0.5 * sector;
  a = abs(a);

  vec2 p = vec2(cos(a), sin(a)) * r;
  vec3 col = vec3(0.0);

  for (int i = 1; i <= 8; i++) {
    if (float(i) > uComplexity) break;
    float fi = float(i);
    float circleRad = fi * 0.12;
    float dCircle = abs(r - circleRad);
    float ringGlow = 0.003 / (dCircle + 0.005);

    vec2 petalPos = p - vec2(circleRad * 0.8, 0.0);
    float dPetal = abs(length(petalPos) - circleRad * 0.45);
    float petalGlow = 0.003 / (dPetal + 0.006);

    float wave = sin(a * fi * 2.0 + tLoop + fi) * 0.5 + 0.5;
    vec3 layerCol = hsv2rgb(vec3(fract(hueShift + fi * 0.12 + tCirc.x * 0.1), 0.85, 1.0));
    col += (ringGlow * 0.8 + petalGlow * 1.2 * wave) * layerCol;
  }

  float centerStar = 0.01 / (r + 0.01);
  col += vec3(1.0, 0.9, 0.7) * centerStar * 0.5;

  col *= glowIntensity * (1.0 + 0.8 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
