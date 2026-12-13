/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Portal",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "wireColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "altColor", "TYPE": "color", "DEFAULT": [0.95, 0.2, 0.6, 1.0] },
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
  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  float aSym = abs(mod(a + loopTime * 0.2, sector) - 0.5 * sector);

  vec2 p = vec2(cos(aSym), sin(aSym)) * r;
  vec3 finalColor = vec3(0.0);

  for(int i = 1; i <= 6; i++) {
    float fi = float(i);
    float radius = fi * 0.12 * (1.0 + beat * 0.04);
    float ringDist = abs(p.x - radius);
    float polyDist = abs(p.x * 0.866 + p.y * 0.5 - radius);
    float wireDist = min(ringDist, polyDist);

    float wave = sin(r * ringScale * 6.2831853 - loopTime * 2.0 + fi);
    float intensity = (0.003 / (wireDist + 0.004)) * (0.8 + 0.4 * wave);

    vec3 c = mix(wireColor.rgb, altColor.rgb, 0.5 + 0.5 * sin(fi + loopTime));
    finalColor += c * intensity;
  }

  float starDist = abs(sin(a * sym * 0.5 + loopTime)) * r - 0.15;
  finalColor += altColor.rgb * (0.002 / (abs(starDist) + 0.005)) * glowIntensity;

  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(finalColor);
    finalColor = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  finalColor *= glowIntensity;
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}
