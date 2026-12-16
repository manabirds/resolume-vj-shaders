/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scaleVal",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "roughness",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "accentColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
float box(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
  // Infinite repeating industrial corridor
  vec3 q = p;
  q.z = mod(p.z + t * 4.0, 4.0) - 2.0;
  
  // Outer heavy gate structure leaving center clear (length(p.xy) > 1.2)
  float c1 = box(q - vec3(0.0, 0.0, 0.0), vec3(2.5, 2.5, 0.4));
  float c2 = box(q - vec3(0.0, 0.0, 0.0), vec3(2.0, 2.0, 0.5));
  
  // Subtract center to keep camera path completely open
  float tunnel = c1 - c2;
  
  // Add rhythmic pillars
  vec3 p2 = q;
  p2.x = abs(p2.x) - 1.8;
  float pillars = box(p2, vec3(0.3, 2.5, 0.3));
  
  return min(tunnel, pillars);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
  
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  
  vec3 ro = vec3(0.0, 0.0, -sin(t) * 1.5);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float d = 0.0;
  float marchedDist = 0.0;
  int steps = 0;
  for(int i = 0; i < 35; i++) {
    vec3 p = ro + rd * marchedDist;
    d = map(p, t);
    if(abs(d) < 0.005 || marchedDist > 15.0) break;
    marchedDist += d;
    steps = i;
  }
  
  vec3 col = vec3(0.02, 0.03, 0.04);
  if(marchedDist < 15.0) {
    vec3 p = ro + rd * marchedDist;
    vec2 e = vec2(0.001, 0.0);
    vec3 n = normalize(vec3(
      map(p + e.xyy, t) - map(p - e.xyy, t),
      map(p + e.yxy, t) - map(p - e.yxy, t),
      map(p + e.yyx, t) - map(p - e.yyx, t)
    ));
    
    vec3 lightPos = vec3(cos(t * 2.0) * 2.0, 2.0, ro.z - 2.0);
    vec3 lightDir = normalize(lightPos - p);
    float diff = max(dot(n, lightDir), 0.1);
    
    float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 32.0) * (1.0 - roughness);
    float ao = clamp(float(steps) / 35.0, 0.1, 1.0);
    
    vec3 metalBase = vec3(0.15, 0.18, 0.22);
    col = metalBase * diff * ao + accentColor.rgb * spec * 2.0;
    col += accentColor.rgb * (1.0 - ao) * 0.3 * glowIntensity;
  }
  
  // Audio bass boost
  col += accentColor.rgb * audioBass * 0.4;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
