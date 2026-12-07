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
      "NAME": "scaleSize",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.y -= 0.2;
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x - p.y < 0.0) ? -1.0 : 1.0);
}

float sdStar(vec2 p, float r, int n, float m) {
  float an = 3.14159265 / float(n);
  float en = 3.14159265 / m;
  vec2 acs = vec2(cos(an), sin(an));
  vec2 ecs = vec2(cos(en), sin(en));
  float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
  p = length(p) * vec2(cos(bn), abs(sin(bn)));
  p -= r * acs;
  p += ecs * clamp(dot(p, ecs), 0.0, r * acs.y / ecs.y);
  return length(p) * sign(p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scaleSize;
  
  float t = TIME * speed * 0.8 + phase * 1.5;
  float pulse = 1.0 + 0.15 * sin(t * 4.0) * (1.0 + audioBass);
  
  vec3 col = vec3(0.02, 0.01, 0.05);
  
  vec2 p = uv;
  p *= 2.0;
  vec2 ip = floor(p);
  vec2 fp = fract(p) - 0.5;
  
  float id = mod(ip.x + ip.y * 3.0, 5.0);
  
  vec2 hp = fp;
  hp *= rot(t * 0.5 + id);
  float d = sdHeart(hp * 1.5);
  
  if (d < 0.3) {
    float spec = smoothstep(0.3, 0.0, d);
    vec3 baseCol = hsv2rgb(vec3(fract(id * 0.2 + hueShift + t * 0.05), 0.8, 0.9));
    baseCol = mix(baseCol, primaryColor.rgb, 0.3);
    col = mix(col, baseCol * (1.0 + audioMed * 0.5), spec);
    float rim = smoothstep(0.0, 0.05, abs(d));
    col += vec3(0.4) * (1.0 - rim) * glowIntensity;
  }
  
  vec2 sp = uv * 3.0;
  sp.y += sin(t + sp.x) * 0.2;
  float starDist = sdStar(sp, 0.3, 5, 2.0);
  if (starDist < 0.2) {
    vec3 sCol = hsv2rgb(vec3(fract(uv.x * 0.5 + hueShift + 0.5), 0.6, 1.0));
    col += sCol * smoothstep(0.2, 0.0, starDist) * (0.8 + audioHigh * 0.7);
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}