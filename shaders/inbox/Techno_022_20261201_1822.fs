/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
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
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "extrusion",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/

float sdBox(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
  vec3 q = p;
  q.xy = mod(p.xy + gridScale * 0.5, gridScale) - gridScale * 0.5;
  float box = sdBox(q, vec3(0.3, 0.3, extrusion));
  float floorPlane = p.z + 1.0;
  return min(floorPlane, box);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec3 ro = vec3(0.0, 0.0, -3.0 + TIME * speed * 0.5);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float t = 0.0;
  int steps = 0;
  for(int i = 0; i < 48; i++) {
    vec3 p = ro + rd * t;
    float d = map(p);
    if(d < 0.001 || t > 20.0) break;
    t += d;
    steps = i;
  }
  
  vec3 col = vec3(0.0);
  if(t < 20.0) {
    float f = float(steps) / 48.0;
    col = vec3(1.0 - f) * glowIntensity;
    col *= vec3(0.8, 0.85, 0.9);
  }
  
  col = mix(col, vec3(col.r * 0.8, col.g * 0.5, col.b * 1.2), hueShift);
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
