/*{
  "DESCRIPTION": "POLYHEDRA v3 - Raymarched faceted crystalline polyhedron with internal refraction glow and orbital light",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POLYHEDRA", "3D", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.68)));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float mapPoly(vec3 p, float t) {
  p.xz = rot(t * 0.6) * p.xz;
  p.yz = rot(t * 0.42) * p.yz;

  vec3 a = abs(p);
  float dOct = (a.x + a.y + a.z - 0.92) * 0.57735;
  float dBox = max(max(a.x, a.y), a.z) - 0.62;
  float dDod = max(max(abs(dot(p, normalize(vec3(1.0, 1.618, 0.0)))),
                       abs(dot(p, normalize(vec3(0.0, 1.0, 1.618))))),
                   abs(dot(p, normalize(vec3(1.618, 0.0, 1.0))))) - 0.68;

  float m = clamp(uMorph + 0.25 * sin(t * 0.5), 0.0, 1.0);
  float d = mix(dOct, dBox, smoothstep(0.0, 0.55, m));
  d = mix(d, dDod, smoothstep(0.45, 1.0, m));
  return d;
}

vec3 calcNormal(vec3 p, float t) {
  vec2 e = vec2(0.002, -0.002);
  return normalize(
    e.xyy * mapPoly(p + e.xyy, t) +
    e.yyx * mapPoly(p + e.yyx, t) +
    e.yxy * mapPoly(p + e.yxy, t) +
    e.xxx * mapPoly(p + e.xxx, t)
  );
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 ro = vec3(0.0, 0.0, 2.35);
  vec3 rd = normalize(vec3(uv, -1.45));

  float dist = 0.0;
  float hit = 0.0;
  vec3 glow = vec3(0.0);

  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * dist;
    float d = mapPoly(p, t);
    glow += pal(0.56 + dist * 0.2 + t * 0.08) * exp(-abs(d) * 14.0) * 0.032;
    if (d < 0.002) {
      hit = 1.0;
      break;
    }
    dist += max(0.015, d * 0.8);
    if (dist > 6.0) break;
  }

  vec3 col = glow;
  if (hit > 0.5) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t);
    vec3 lDir = normalize(vec3(0.65, 0.8, 0.75));
    float diff = max(0.0, dot(n, lDir));
    float spec = pow(max(0.0, dot(reflect(-lDir, n), -rd)), 28.0);
    float fres = pow(1.0 - max(0.0, dot(n, -rd)), 3.0);
    col += pal(0.52 + dot(n, vec3(0.4, 0.7, 0.2)) * 0.35 + t * 0.06) * (0.2 + 0.75 * diff + 0.9 * fres)
         + vec3(1.0, 0.96, 0.92) * spec * 1.1;
  }

  col += pal(0.08 + length(uv) * 0.35 - t * 0.06) * exp(-abs(length(uv) - 0.62) * 12.0) * 0.3;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
