/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float box(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
  p.xy = mod(p.xy + 2.0, 4.0) - 2.0;
  float d1 = box(p, vec3(0.8, 0.8, 4.0));
  float d2 = box(p + vec3(0.0, 0.0, sin(t) * 1.5), vec3(1.2, 1.2, 0.2));
  return max(-d1 + 0.3, d2);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  
  vec3 ro = vec3(0.0, 0.0, -3.0 + t);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float d = 0.0;
  float toi = 0.0;
  for (int i = 0; i < 32; i++) {
    vec3 p = ro + rd * toi;
    d = map(p, t);
    if (d < 0.001 || toi > 10.0) break;
    toi += d;
  }
  
  vec3 col = vec3(0.0);
  if (toi < 10.0) {
    vec3 p = ro + rd * toi;
    vec2 e = vec2(0.001, 0.0);
    vec3 n = normalize(vec3(
      map(p + e.xyy, t) - map(p - e.xyy, t),
      map(p + e.yxy, t) - map(p - e.yxy, t),
      map(p + e.yyx, t) - map(p - e.yyx, t)
    ));
    
    vec3 lightPos = vec3(cos(t * 2.0) * 2.0, sin(t * 2.0) * 2.0, ro.z);
    vec3 l = normalize(lightPos - p);
    float diff = max(dot(n, l), 0.0);
    float spec = pow(max(dot(reflect(-l, n), -rd), 0.0), 32.0);
    
    col = vec3(0.1, 0.12, 0.15) * diff + vec3(1.0, 0.2, 0.1) * spec * uGlow;
    col += vec3(0.0, 0.6, 0.9) * (1.0 - abs(dot(n, rd))) * 0.5;
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
