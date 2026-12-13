/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal Facets",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "cellScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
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

vec2 voronoi(vec2 p, vec2 loopOffset) {
  vec2 g = floor(p);
  vec2 f = fract(p);
  float minD = 8.0;
  vec2 minPoint = vec2(0.0);
  for(int y = -1; y <= 1; y++) {
    for(int x = -1; x <= 1; x++) {
      vec2 lattice = vec2(float(x), float(y));
      vec2 offset = sin(lattice + g.yx * 2.13 + loopOffset) * 0.45 + 0.5;
      vec2 r = lattice + offset - f;
      float d = dot(r, r);
      if(d < minD) {
        minD = d;
        minPoint = r;
      }
    }
  }
  return minPoint;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 loopOffset = vec2(cos(loopTime), sin(loopTime)) * 1.5;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  vec2 vN = voronoi(uv * cellScale, loopOffset);
  vec3 n = normalize(vec3(vN.x, vN.y, 0.35));
  vec3 l = normalize(vec3(loopOffset.x, loopOffset.y, 1.0));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(l + v);

  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(n, h), 0.0), specularPower) * (1.0 + beat * 0.8);
  float edge = 0.008 / (length(vN) + 0.008);

  vec3 gem = gemColor.rgb;
  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(gem);
    gem = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  float redDisp = sin(dot(n.xy + dispersion, vec2(12.0, 8.0)) + loopTime);
  float grnDisp = sin(dot(n.xy, vec2(12.0, 8.0)) + loopTime);
  float bluDisp = sin(dot(n.xy - dispersion, vec2(12.0, 8.0)) + loopTime);
  vec3 dispColor = vec3(redDisp, grnDisp, bluDisp) * 0.5 + 0.5;

  vec3 col = gem * (diff * 0.7 + 0.1) + dispColor * 0.4 + vec3(spec * 1.2) + gem * edge * 0.8;
  col *= glowIntensity;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
