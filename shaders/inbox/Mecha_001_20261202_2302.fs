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
      "NAME": "coreGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "gearDensity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "pistonExt",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    }
  ]
}*/

vec3 hue2rgb(float c) {
  vec3 p = abs(fract(c + vec3(0.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0);
  return clamp(p - 1.0, 0.0, 1.0);
}

float smin(float a, float b, float k) {
  float h = clamp(0.5 + 0.5 * (b - a) / k, 0.0, 1.0);
  return mix(b, a, h) - k * h * (1.0 - h);
}

float map(vec3 p, float t) {
  vec3 q = p;
  q.z = mod(p.z + 2.0, 4.0) - 2.0;
  float d = 2.5 - length(q.xy);
  float angle = atan(q.y, q.x);
  float teeth = sin(angle * gearDensity + t * 2.0);
  float gear = length(q.xy) - (1.5 + 0.1 * teeth * pistonExt);
  d = max(d, -gear);
  float pistons = abs(mod(q.xy.x + 0.5, 1.0) - 0.5) - 0.1;
  d = smin(d, length(q.xy) - (0.8 + 0.2 * sin(t * 4.0 + q.z)), 0.2);
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= zoom;
  float t = TIME * speed;
  vec3 ro = vec3(0.0, 0.0, -t * 2.0);
  vec3 rd = normalize(vec3(uv, 1.0));
  float d = 0.0;
  float acc = 0.0;
  vec3 p = ro;
  for(int i = 0; i < 40; i++) {
    float dt = map(p, t);
    if(dt < 0.001 || d > 15.0) break;
    d += dt;
    p = ro + rd * d;
    acc += 0.1 / (1.0 + dt * dt * 10.0);
  }
  vec3 baseCol = hue2rgb(hueShift + length(p.xy) * 0.2 + t * 0.1);
  vec3 col = baseCol * acc * 0.15 * coreGlow;
  float core = 1.0 - smoothstep(0.0, 1.2, length(uv));
  col += baseCol * core * 0.5;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}